using Microsoft.Data.Sqlite;
using MUP_helper.Models;

namespace MUP_helper.Services.Storage;

/// <summary>Всё состояние программы, которое хранится в базе данных.</summary>
public sealed record AppSnapshot(
    IReadOnlyList<StudyGroup> Groups,
    IReadOnlyList<Student> Students,
    IReadOnlyList<Discipline> Disciplines,
    IReadOnlyList<Teacher> Teachers,
    IReadOnlyDictionary<string, string> Settings);

/// <summary>
/// Локальная база данных SQLite. Знает только про модели и SQL,
/// про интерфейс и ViewModel ничего не знает.
/// </summary>
public sealed class AppDatabase
{
    private const int SchemaVersion = 2;
    private const string InitializedKey = "initialized";

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS study_groups (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            name        TEXT NOT NULL,
            specialty   TEXT NOT NULL DEFAULT '',
            study_form  TEXT NOT NULL DEFAULT 'Очная'
        );
        CREATE UNIQUE INDEX IF NOT EXISTS ux_study_groups_name
            ON study_groups (name) WHERE name <> '';

        CREATE TABLE IF NOT EXISTS students (
            id                  INTEGER PRIMARY KEY AUTOINCREMENT,
            full_name           TEXT NOT NULL,
            record_book_number  TEXT NOT NULL,
            group_name          TEXT NOT NULL DEFAULT ''
        );
        CREATE UNIQUE INDEX IF NOT EXISTS ux_students_record_book
            ON students (record_book_number) WHERE record_book_number <> '';

        CREATE TABLE IF NOT EXISTS disciplines (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            name        TEXT NOT NULL,
            total_hours TEXT NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS teachers (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            full_name   TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS settings (
            setting_key     TEXT PRIMARY KEY,
            setting_value   TEXT NOT NULL
        );
        """;

    private readonly string _connectionString;

    public AppDatabase(string? filePath = null)
    {
        FilePath = filePath ?? DefaultPath;

        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            // Без пула файл не остаётся занятым после закрытия соединения,
            // поэтому его можно копировать как резервную копию (Ф-7.4).
            Pooling = false
        }.ToString();
    }

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MUP_helper",
        "mup_helper.db");

    public string FilePath { get; }

    /// <summary>Создаёт файл и таблицы, если их ещё нет.</summary>
    public void Initialize()
    {
        using var connection = Open();

        var version = Convert.ToInt32(Scalar(connection, null, "PRAGMA user_version;"));
        if (version >= SchemaVersion)
            return;

        using var transaction = connection.BeginTransaction();
        Execute(connection, transaction, Schema);

        // Версия 2: билеты и ведомости больше не хранятся, они живут только до закрытия
        // программы и сохраняются экспортом. Удаляем таблицы, оставшиеся от версии 1.
        Execute(connection, transaction, """
            DROP TABLE IF EXISTS ticket_questions;
            DROP TABLE IF EXISTS tickets;
            DROP TABLE IF EXISTS statement_rows;
            DROP TABLE IF EXISTS statements;
            """);

        Execute(connection, transaction, $"PRAGMA user_version = {SchemaVersion};");
        transaction.Commit();
    }

    /// <summary>
    /// Читает все данные. Возвращает null, если в базе ещё ни разу ничего не сохраняли
    /// (первый запуск) — тогда остаются данные по умолчанию.
    /// </summary>
    public AppSnapshot? Load()
    {
        using var connection = Open();

        var settings = new Dictionary<string, string>();
        using (var command = Command(connection, null, "SELECT setting_key, setting_value FROM settings;"))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                settings[reader.GetString(0)] = reader.GetString(1);
        }

        if (!settings.ContainsKey(InitializedKey))
            return null;

        var groups = new List<StudyGroup>();
        using (var command = Command(connection, null,
                   "SELECT name, specialty, study_form FROM study_groups ORDER BY id;"))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                groups.Add(new StudyGroup
                {
                    Name = reader.GetString(0),
                    Specialty = reader.GetString(1),
                    StudyForm = reader.GetString(2)
                });
            }
        }

        var students = new List<Student>();
        using (var command = Command(connection, null,
                   "SELECT full_name, record_book_number, group_name FROM students ORDER BY id;"))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                students.Add(new Student
                {
                    FullName = reader.GetString(0),
                    RecordBookNumber = reader.GetString(1),
                    GroupName = reader.GetString(2)
                });
            }
        }

        var disciplines = new List<Discipline>();
        using (var command = Command(connection, null,
                   "SELECT name, total_hours FROM disciplines ORDER BY id;"))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                disciplines.Add(new Discipline { Name = reader.GetString(0), TotalHours = reader.GetString(1) });
        }

        var teachers = new List<Teacher>();
        using (var command = Command(connection, null, "SELECT full_name FROM teachers ORDER BY id;"))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                teachers.Add(new Teacher { FullName = reader.GetString(0) });
        }

        return new AppSnapshot(
            groups,
            students,
            disciplines,
            teachers,
            settings);
    }

    /// <summary>
    /// Полностью перезаписывает данные одной транзакцией: при сбое остаётся предыдущее
    /// сохранённое состояние. Возвращает предупреждения о записях, которые не сохранены
    /// из-за нарушения уникальности (Ф-4.5).
    /// </summary>
    public IReadOnlyList<string> Save(AppSnapshot snapshot)
    {
        var warnings = new List<string>();

        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        foreach (var table in new[]
                 {
                     "students", "study_groups", "disciplines", "teachers", "settings"
                 })
        {
            Execute(connection, transaction, $"DELETE FROM {table};");
        }

        var groupNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var group in snapshot.Groups)
        {
            var name = group.Name.Trim();

            if (name.Length > 0 && !groupNames.Add(name))
            {
                warnings.Add($"Группа «{name}» указана несколько раз — повторная запись не сохранена.");
                continue;
            }

            Execute(connection, transaction,
                "INSERT INTO study_groups (name, specialty, study_form) VALUES ($name, $specialty, $form);",
                ("$name", name), ("$specialty", group.Specialty), ("$form", group.StudyForm));
        }

        var recordBooks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var student in snapshot.Students)
        {
            var recordBook = student.RecordBookNumber.Trim();

            if (recordBook.Length > 0 && !recordBooks.Add(recordBook))
            {
                warnings.Add($"Номер зачётной книжки {recordBook} повторяется " +
                             $"(«{student.FullName.Trim()}») — запись не сохранена.");
                continue;
            }

            Execute(connection, transaction,
                "INSERT INTO students (full_name, record_book_number, group_name) " +
                "VALUES ($name, $book, $group);",
                ("$name", student.FullName), ("$book", recordBook), ("$group", student.GroupName));
        }

        foreach (var discipline in snapshot.Disciplines)
        {
            Execute(connection, transaction,
                "INSERT INTO disciplines (name, total_hours) VALUES ($name, $hours);",
                ("$name", discipline.Name), ("$hours", discipline.TotalHours));
        }

        foreach (var teacher in snapshot.Teachers)
        {
            Execute(connection, transaction,
                "INSERT INTO teachers (full_name) VALUES ($name);",
                ("$name", teacher.FullName));
        }

        foreach (var (key, value) in snapshot.Settings)
        {
            Execute(connection, transaction,
                "INSERT INTO settings (setting_key, setting_value) VALUES ($key, $value);",
                ("$key", key), ("$value", value));
        }

        Execute(connection, transaction,
            "INSERT OR REPLACE INTO settings (setting_key, setting_value) VALUES ($key, '1');",
            ("$key", InitializedKey));

        transaction.Commit();
        return warnings;
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static SqliteCommand Command(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;

        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);

        return command;
    }

    private static void Execute(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        using var command = Command(connection, transaction, sql, parameters);
        command.ExecuteNonQuery();
    }

    private static object? Scalar(SqliteConnection connection, SqliteTransaction? transaction, string sql)
    {
        using var command = Command(connection, transaction, sql);
        return command.ExecuteScalar();
    }

    private static long Insert(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        using var command = Command(connection, transaction, sql + " SELECT last_insert_rowid();", parameters);
        return Convert.ToInt64(command.ExecuteScalar());
    }
}

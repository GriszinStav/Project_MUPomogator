namespace MUP_helper.Models;

/// <summary>
/// Запись справочника, которую нельзя менять, пока пользователь
/// не нажал кнопку «Редактировать».
/// </summary>
public abstract class EditableObject : ObservableObject
{
    private bool _isEditing;
    private string[]? _backup;

    public bool IsEditing
    {
        get => _isEditing;
        private set => SetField(ref _isEditing, value);
    }

    /// <summary>Запись создана только что и ни разу не подтверждена кнопкой «Готово».</summary>
    public bool IsNew { get; private set; }

    /// <summary>Новая запись: сразу открыта для ввода, откатывать нечего.</summary>
    public void StartNew()
    {
        IsNew = true;
        IsEditing = true;
    }

    /// <summary>Открывает запись для правки и запоминает исходные значения.</summary>
    public void BeginEdit()
    {
        _backup = CaptureValues();
        IsEditing = true;
    }

    /// <summary>Принимает изменения.</summary>
    public void CommitEdit()
    {
        _backup = null;
        IsNew = false;
        IsEditing = false;
    }

    /// <summary>Возвращает значения, которые были до начала правки.</summary>
    public void CancelEdit()
    {
        if (_backup is not null)
            RestoreValues(_backup);

        _backup = null;
        IsEditing = false;
    }

    protected abstract string[] CaptureValues();

    protected abstract void RestoreValues(string[] values);
}

using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace MUP_helper.Services;

public static class FileSaveService
{
    public static async Task<string?> SaveAsync(
        TopLevel? topLevel,
        string title,
        string suggestedName,
        string extension,
        string fileTypeName,
        byte[] data)
    {
        if (topLevel is null)
            return null;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = title,
            SuggestedFileName = Sanitize(suggestedName),
            DefaultExtension = extension,
            ShowOverwritePrompt = true,
            FileTypeChoices = new[]
            {
                new FilePickerFileType(fileTypeName) { Patterns = new[] { "*." + extension } }
            }
        });

        if (file is null)
            return null;

        await using var stream = await file.OpenWriteAsync();

        if (stream.CanSeek)
            stream.SetLength(0);

        await stream.WriteAsync(data);

        return file.Path.IsAbsoluteUri ? file.Path.LocalPath : file.Name;
    }

    private static string Sanitize(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(ch => invalid.Contains(ch) ? '-' : ch).ToArray()).Trim();
        return cleaned.Length == 0 ? "Документ" : cleaned;
    }
}
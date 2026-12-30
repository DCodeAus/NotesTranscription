namespace VaultTranscriber;

public class NoteWriter
{
    /// <summary>
    /// Saves transcribed text as a Markdown file at the given path, creating folders as needed.
    /// </summary>
    public void SaveNote(string content, string outputPath)
    {
        string? directory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(outputPath, content);
    }
}
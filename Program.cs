// Notes Transcription: turns handwritten notes in a PDF into a Markdown note.
//
// Usage:  dotnet run -- <input.pdf> [output.md]
//
// Needs Ghostscript (the `gs` command) and an OpenAI API key in the
// OPENAI_API_KEY environment variable. If no output path is given, the note is
// saved next to where you run the program, named after the PDF
// (for example lecture-3.pdf becomes lecture-3.md).

using VaultTranscriber;

bool helpRequested = args.Length == 1 && args[0] is "-h" or "--help";
if (helpRequested || args.Length < 1 || args.Length > 2)
{
    Console.WriteLine("Usage: dotnet run -- <input.pdf> [output.md]");
    Console.WriteLine();
    Console.WriteLine("  input.pdf   The PDF of handwritten notes to transcribe.");
    Console.WriteLine("  output.md   Where to save the Markdown note (optional).");
    Console.WriteLine("              Defaults to the PDF's name with .md, in the current folder.");
    Console.WriteLine();
    Console.WriteLine("Set the OPENAI_API_KEY environment variable before running.");
    return helpRequested ? 0 : 1;
}

string pdfPath = args[0];
if (!File.Exists(pdfPath))
{
    Console.Error.WriteLine($"Input file not found: {pdfPath}");
    return 1;
}

string noteOutputPath = args.Length == 2
    ? args[1]
    : Path.GetFileNameWithoutExtension(pdfPath) + ".md";

// Check for the API key before doing any work, so a missing key fails fast.
// The key itself is never printed.
HandwritingTranscriber transcriber;
try
{
    transcriber = new HandwritingTranscriber();
}
catch (InvalidOperationException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

// Page images go in a fresh temporary folder for each run, so pages from an
// earlier PDF can never end up in this note. The folder is deleted at the end.
string tempFolder = Path.Combine(Path.GetTempPath(), $"notes-transcription-{Guid.NewGuid():N}");

try
{
    var extractor = new PdfPageExtractor();
    List<string> pagePaths = extractor.ExtractPages(pdfPath, tempFolder);
    Console.WriteLine($"Extracted {pagePaths.Count} page(s).");

    var combinedTranscription = new System.Text.StringBuilder();
    for (int i = 0; i < pagePaths.Count; i++)
    {
        Console.WriteLine($"Transcribing page {i + 1} of {pagePaths.Count}...");
        string transcription = await transcriber.TranscribePage(pagePaths[i]);
        combinedTranscription.Append(transcription).Append("\n\n");
    }

    var writer = new NoteWriter();
    writer.SaveNote(combinedTranscription.ToString(), noteOutputPath);
    Console.WriteLine($"Saved note to {noteOutputPath}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Transcription failed: {ex.Message}");
    return 1;
}
finally
{
    if (Directory.Exists(tempFolder))
    {
        Directory.Delete(tempFolder, recursive: true);
    }
}

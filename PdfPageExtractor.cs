using System.Diagnostics;

namespace VaultTranscriber;

public class PdfPageExtractor
{
    /// <summary>
    /// Flattens and rasterises each page of a PDF into a PNG image using Ghostscript.
    /// Handles PDFs where handwriting is stored as annotation layers (e.g. Boox devices).
    /// </summary>
    public List<string> ExtractPages(string pdfPath, string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        string outputPattern = Path.Combine(outputFolder, "page-%03d.png");

        var startInfo = new ProcessStartInfo
        {
            FileName = "gs",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        // ArgumentList passes each value as-is, so paths with spaces or quotes work.
        foreach (string argument in new[]
        {
            "-q", "-dSAFER", "-sDEVICE=png16m", "-r300", "-dNOPAUSE", "-dBATCH",
            "-dTextAlphaBits=4", "-dGraphicsAlphaBits=4",
            $"-sOutputFile={outputPattern}", pdfPath
        })
        {
            startInfo.ArgumentList.Add(argument);
        }

        Process? started;
        try
        {
            started = Process.Start(startInfo);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            started = null;
        }
        using Process process = started
            ?? throw new InvalidOperationException("Could not start Ghostscript. Is the gs command installed?");

        // Read both output streams while Ghostscript runs, so a full buffer can't stall it.
        Task<string> stdout = process.StandardOutput.ReadToEndAsync();
        Task<string> stderr = process.StandardError.ReadToEndAsync();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"Ghostscript failed: {stderr.Result}{stdout.Result}");
        }

        return Directory.GetFiles(outputFolder, "page-*.png").OrderBy(f => f).ToList();
    }
}
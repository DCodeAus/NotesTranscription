# Notes Transcription

A small C# command-line tool that turns **handwritten notes in a PDF into a
Markdown note**, ready for a notes app such as Obsidian. It was built for PDFs
exported from e-ink tablets (for example Boox), where handwriting is stored as
annotation layers, but it works on scanned pages too.

## How it works

1. **`PdfPageExtractor`** flattens each PDF page into a 300 dpi PNG image using
   [Ghostscript](https://www.ghostscript.com).
2. **`HandwritingTranscriber`** sends each image to OpenAI's `gpt-4o` model and
   asks for a faithful Markdown transcription, keeping headings and bullet points.
3. **`NoteWriter`** joins the pages together and saves them as one `.md` file.

`Program.cs` runs the three steps in order. The page images are written to a
temporary folder that is deleted when the run finishes.

## Requirements

- The [.NET 10 SDK](https://dotnet.microsoft.com/download). Check with `dotnet --version`.
- Ghostscript, which provides the `gs` command. On a Mac: `brew install ghostscript`.
  On Windows, install it from the Ghostscript site and make sure `gs` is on your `PATH`.
- An [OpenAI API key](https://platform.openai.com/api-keys). It is billed per
  use: each page is one image request.

## Usage

```bash
export OPENAI_API_KEY="sk-..."
dotnet run -- <input.pdf> [output.md]
```

| Argument | Required | What it is |
| --- | --- | --- |
| `input.pdf` | Yes | The PDF of handwritten notes |
| `output.md` | No | Where to save the note. Defaults to the PDF's name with `.md`, in the current folder |

Examples:

```bash
# Saves lecture-3.md in the current folder
dotnet run -- ~/Documents/lecture-3.pdf

# Saves straight into an Obsidian vault
dotnet run -- ~/Documents/lecture-3.pdf ~/Obsidian/Uni/lecture-3.md
```

Run `dotnet run -- --help` to see the usage message. Typical output for a
three-page PDF:

```
Extracted 3 page(s).
Transcribing page 1 of 3...
Transcribing page 2 of 3...
Transcribing page 3 of 3...
Saved note to lecture-3.md
```

The API key is read from the `OPENAI_API_KEY` environment variable only. It is
never written to disk or printed.

## Privacy

- **Every page image is sent to OpenAI's API** to be read. Don't run it on
  anything you wouldn't want to upload. How OpenAI handles API data is covered
  by their API data usage policies.
- Nothing else leaves your computer. Page images are kept in a temporary
  folder and deleted at the end of each run.

## Things to know

- **An existing note at the output path is overwritten.**
- Transcription quality depends on your handwriting and the scan. Check the
  note before relying on it.
- `bin/`, `obj/`, PDFs and generated notes are listed in `.gitignore` so they
  don't end up in git by accident.

## Licence

MIT. See [LICENSE](LICENSE).

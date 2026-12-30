using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace VaultTranscriber;

public class HandwritingTranscriber
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public HandwritingTranscriber()
    {
        _apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException("The OPENAI_API_KEY environment variable is not set.");

        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    /// <summary>
    /// Sends a single page image to the vision model and returns the transcribed Markdown text.
    /// </summary>
    public async Task<string> TranscribePage(string imagePath)
    {
        byte[] imageBytes = File.ReadAllBytes(imagePath);
        string base64Image = Convert.ToBase64String(imageBytes);
        string dataUrl = $"data:image/png;base64,{base64Image}";

        var requestBody = new
        {
            model = "gpt-4o",
            messages = new object[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = "Transcribe this handwritten note faithfully into plain Markdown text. Do not wrap the output in a code block or triple backticks. Preserve headings, bullet points, and structure where evident. Only return the transcription itself, no commentary." },
                        new { type = "image_url", image_url = new { url = dataUrl } }
                    }
                }
            }
        };

        HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
            "https://api.openai.com/v1/chat/completions", requestBody);

        response.EnsureSuccessStatusCode();

        string responseJson = await response.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(responseJson);

        string? transcribedText = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();
        string result = transcribedText ?? string.Empty;
        result = result.Trim();

        if (result.StartsWith("```"))
        {
            int firstNewline = result.IndexOf('\n');
            int lastFence = result.LastIndexOf("```");
            if (firstNewline != -1 && lastFence > firstNewline)
            {
                result = result[(firstNewline + 1)..lastFence].Trim();
            }
        }

        return result;
    }
}
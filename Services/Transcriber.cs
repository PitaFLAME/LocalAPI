using System.Net.Http.Headers;

namespace LocalApiNet.Services;

public class Transcriber(IConfiguration config)
{
    private readonly HttpClient _http = new();

    public async Task<string> TranscribeAsync(byte[] wav, CancellationToken ct)
    {
        var baseUrl = config["Stt:BaseUrl"] ?? throw new InvalidOperationException("Stt:BaseUrl is not set");
        var key = config["Stt:ApiKey"] ?? throw new InvalidOperationException("Stt:ApiKey is not set");
        var model = config["Stt:Model"] ?? throw new InvalidOperationException("Stt:Model is not set");

        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(wav);
        file.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
        form.Add(file, "file", "audio.wav");
        form.Add(new StringContent(model), "model");
        form.Add(new StringContent("en"), "language");
        form.Add(new StringContent("json"), "response_format");

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/audio/transcriptions")
        {
            Content = form
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);

        using var response = await _http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TranscriptionResult>(ct);
        return result?.Text?.Trim() ?? "";
    }

    private record TranscriptionResult(string? Text);
}
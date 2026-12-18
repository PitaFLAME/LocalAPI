using System.Text;
using Microsoft.AspNetCore.Http.Features;
using LocalApiNet.Services;

namespace LocalApiNet.Endpoints;

public static class AudioEndpoints
{
    private const int MaxBytes = 5 * 1024 * 1024;

    public static void MapAudioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/audioin", async (HttpRequest request, Transcriber transcriber, IHostEnvironment env, ILogger<Transcriber> logger, CancellationToken ct) =>
        {
            if (request.HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } limit)
                limit.MaxRequestBodySize = MaxBytes;
            if (request.ContentLength > MaxBytes)
                return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);

            using var buffer = new MemoryStream();
            await request.Body.CopyToAsync(buffer, ct);
            var wav = buffer.ToArray();

            if (wav.Length < 44 || Encoding.ASCII.GetString(wav, 0, 4) != "RIFF" || Encoding.ASCII.GetString(wav, 8, 4) != "WAVE")
                return Results.BadRequest(new { error = "Body must be a WAV file" });

            var folder = Path.Combine(env.ContentRootPath, "data", "audio");
            Directory.CreateDirectory(folder);
            DeleteOldClips(folder, logger);
            var path = Path.Combine(folder, $"{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}.wav");
            await File.WriteAllBytesAsync(path, wav, ct);

            string transcript;
            try
            {
                transcript = await transcriber.TranscribeAsync(wav, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Transcription failed for {Path}", path);
                return Results.Json(new { error = "Transcription failed" }, statusCode: StatusCodes.Status502BadGateway);
            }

            logger.LogInformation("Audio in: {Bytes} bytes, transcript: {Transcript}", wav.Length, transcript);

            if (transcript.Length == 0)
                return Results.UnprocessableEntity(new { error = "No speech detected" });

            var line = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\t{transcript.ReplaceLineEndings(" ")}{Environment.NewLine}";
            await File.AppendAllTextAsync(Path.Combine(env.ContentRootPath, "data", "transcripts.txt"), line, ct);

            return Results.Ok(new { transcript });
        });
    }

    private static void DeleteOldClips(string folder, ILogger logger)
    {
        var cutoff = DateTime.UtcNow.AddHours(-24);
        foreach (var file in Directory.EnumerateFiles(folder, "*.wav"))
        {
            try
            {
                if (File.GetLastWriteTimeUtc(file) < cutoff) File.Delete(file);
            }
            catch (IOException ex)
            {
                logger.LogWarning(ex, "Could not delete old clip {File}", file);
            }
        }
    }
}
using System.Text.Json.Serialization;
using LocalApiNet.Models;
using LocalApiNet.Templates;

namespace LocalApiNet.Services;

public class SurveySender(IConfiguration config, Mailer mailer, ILogger<SurveySender> logger)
{
    private readonly HttpClient _http = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<(int Sent, int Failed)> SendPendingAsync()
    {
        var url = config["Supabase:Url"] ?? throw new InvalidOperationException("Supabase:Url is not set");
        var key = config["Supabase:SecretKey"] ?? throw new InvalidOperationException("Supabase:SecretKey is not set");
        var table = $"{url}/rest/v1/tickets";

        await _lock.WaitAsync();
        try
        {
            using var query = Request(HttpMethod.Get, $"{table}?status=eq.survey&select=case_number,name,email&limit=20", key);
            using var response = await _http.SendAsync(query);
            response.EnsureSuccessStatusCode();
            var tickets = await response.Content.ReadFromJsonAsync<List<SurveyTicket>>() ?? [];

            int sent = 0, failed = 0;
            foreach (var ticket in tickets)
            {
                try
                {
                    var (subject, body) = EmailTemplates.Survey(new SurveyRequest(ticket.Email, ticket.Name, ticket.CaseNumber));
                    await mailer.SendAsync(ticket.Email, subject, body);

                    using var close = Request(HttpMethod.Patch, $"{table}?case_number=eq.{ticket.CaseNumber}", key);
                    close.Content = JsonContent.Create(new { status = "closed" });
                    using var closed = await _http.SendAsync(close);
                    closed.EnsureSuccessStatusCode();
                    sent++;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Survey failed for {CaseNumber}", ticket.CaseNumber);
                    failed++;
                }
            }
            return (sent, failed);
        }
        finally
        {
            _lock.Release();
        }
    }

    private static HttpRequestMessage Request(HttpMethod method, string url, string key)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("apikey", key);
        return request;
    }

    private record SurveyTicket(
        [property: JsonPropertyName("case_number")] string CaseNumber, string Name, string Email);
}
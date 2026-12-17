using LocalApiNet.Models;
using LocalApiNet.Templates;

namespace LocalApiNet.Services;

public class AssignmentScheduler(Mailer mailer, IHostApplicationLifetime lifetime, ILogger<AssignmentScheduler> logger)
{
    public void Schedule(string to, string name, string caseNumber) =>
        _ = SendLaterAsync(new TicketAssignedRequest(to, name, caseNumber, "Pita"));

    private async Task SendLaterAsync(TicketAssignedRequest request)
    {
        try
        {
            var delay = TimeSpan.FromSeconds(Random.Shared.Next(120, 301));
            await Task.Delay(delay, lifetime.ApplicationStopping);

            var (subject, body) = EmailTemplates.Assigned(request);
            await mailer.SendAsync(request.To, subject, body);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            logger.LogError(ex, "Assignment email failed for {CaseNumber}", request.CaseNumber);
        }
    }
}
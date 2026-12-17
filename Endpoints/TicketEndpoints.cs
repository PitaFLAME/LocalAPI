using LocalApiNet.Models;
using LocalApiNet.Services;
using LocalApiNet.Templates;

namespace LocalApiNet.Endpoints;

public static class TicketEndpoints
{
    public static void MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/tickets/newticket", async (TicketCreatedRequest request, Mailer mailer, TicketCounter counter, AssignmentScheduler assignments) =>
        {
            var caseNumber = counter.Next().ToString("D8");
            var (subject, body) = EmailTemplates.Created(request, caseNumber);
            await mailer.SendAsync(request.To, subject, body);
            assignments.Schedule(request.To, request.Name, caseNumber);
            return Results.Ok(new { sent = true, caseNumber });
        });

        app.MapPost("/tickets/assigned", async (TicketAssignedRequest request, Mailer mailer) =>
        {
            var (subject, body) = EmailTemplates.Assigned(request);
            await mailer.SendAsync(request.To, subject, body);
            return Results.Ok(new { sent = true });
        });
        app.MapPost("/tickets/message", async (MessageRequest request, Mailer mailer) =>
        {
            var (subject, body) = EmailTemplates.Message(request);
            await mailer.SendAsync(request.To, subject, body);
            return Results.Ok(new { sent = true });
        });

        app.MapPost("/tickets/surveys", async (SurveySender surveys) =>
        {
            var (sent, failed) = await surveys.SendPendingAsync();
            return Results.Ok(new { sent, failed });
        });
    }
}
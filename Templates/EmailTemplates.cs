using LocalApiNet.Models;

namespace LocalApiNet.Templates;

public static class EmailTemplates
{
    public static (string Subject, string Body) Created(TicketCreatedRequest r, string caseNumber) => (
        $"{caseNumber} - Support Ticket with Pita.blue Support Team",
        $"""
        Hi {r.Name},

        A ticket has been created with pita.blue support:
        Case Number: {caseNumber}
        Subject: {r.Subject}

        We'll be reaching out as soon as our team has a chance to process this request.  Thank you for contacting us.

        Regards,
        """);

    public static (string Subject, string Body) Assigned(TicketAssignedRequest r) => (
        $"{r.CaseNumber} - Your Support Ticket has been assigned",
        $"""
        Hi {r.Name},

        Your Support Ticket has been assigned to {r.Assignee}.  Please stand by as we review your support request.

        Regards,
        """);

    public static (string Subject, string Body) Message(MessageRequest r) => (
        $"{r.CaseNumber} - Update on your Support Ticket",
        $"""
        Hi {r.Name},

        {r.Message}

        Regards,
        """);

    public static (string Subject, string Body) Survey(SurveyRequest r) => (
        $"{r.CaseNumber} - How did we do?",
        $"""
        Hi {r.Name},

        Your Support Ticket {r.CaseNumber} has been closed.  How did we do?  Reply to this email with a rating from 1 to 5, plus any comments.

        Regards,
        """);
}
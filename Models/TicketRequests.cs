using System.ComponentModel.DataAnnotations;

namespace LocalApiNet.Models;

public record TicketCreatedRequest(
    [Required, EmailAddress] string To,
    [Required, StringLength(80)] string Name,
    [Required, StringLength(120), RegularExpression(@"^[^\r\n]*$")] string Subject,
    [Required, StringLength(2000)] string Details);

public record TicketAssignedRequest(
    [Required, EmailAddress] string To,
    [Required, StringLength(80)] string Name,
    [Required, RegularExpression(@"^[^\r\n]*$")] string CaseNumber,
    [Required, StringLength(80)] string Assignee);

public record MessageRequest(
    [Required, EmailAddress] string To,
    [Required, StringLength(80)] string Name,
    [Required, RegularExpression(@"^[^\r\n]*$")] string CaseNumber,
    [Required, StringLength(5000)] string Message);

public record SurveyRequest(
    [Required, EmailAddress] string To,
    [Required, StringLength(80)] string Name,
    [Required, RegularExpression(@"^[^\r\n]*$")] string CaseNumber);
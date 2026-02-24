using System.ComponentModel.DataAnnotations;

namespace MinimalApiApp.Core.Requests;

public class PatchStudentStatusRequest
{
    [Required] public required bool IsActive { get; init; }
}
using AcademicAdvisingProject.Models.Academic;

namespace AcademicAdvising.Api.Domain.Risk;

public sealed class RiskDetectionRun
{
    public long RunId { get; set; }
    public required string TriggerType { get; set; }
    public int SemesterId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public int StudentsEvaluated { get; set; }
    public int RisksCreated { get; set; }
    public int RisksResolved { get; set; }
    public required string Status { get; set; }
    public Semester Semester { get; set; } = null!;
}

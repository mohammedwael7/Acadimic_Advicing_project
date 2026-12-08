
using AcademicAdvisingProject.Models.IdentityAndAccess;
using AcademicAdvisingProject.Models.Academic;

namespace AcademicAdvising.Api.Domain.Risk;

public sealed class AcademicWarning
{
    public int WarningId { get; set; }
    public int StudentId { get; set; }
    public int SemesterId { get; set; }
    public byte WarningNumber { get; set; }
    public long? RiskId { get; set; }
    public required string ReasonCode { get; set; }
    public decimal? GpaAtIssue { get; set; }
    public required string Status { get; set; }
    public int? IssuedByUserId { get; set; }
    public DateTime? IssuedAt { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public int? ResolvedByUserId { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public int? ResolvedSemesterId { get; set; }
    public string? ResolutionNote { get; set; }
    public Student Student { get; set; } = null!;
    public AcademicRisk? Risk { get; set; }
    public Semester Semester { get; set; } = null!;
    public Semester? ResolvedSemester { get; set; }
    public User? IssuedByUser { get; set; }
    public User? ResolvedByUser { get; set; }
    public ICollection<ImprovementPlan> ImprovementPlans { get; set; } = new List<ImprovementPlan>();
}

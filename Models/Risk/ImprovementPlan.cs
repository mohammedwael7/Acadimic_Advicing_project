using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvising.Api.Domain.Risk;

public sealed class ImprovementPlan
{
    public int ImprovementPlanId { get; set; }
    public int StudentId { get; set; }
    public long? RiskId { get; set; }
    public int? WarningId { get; set; }
    public string? SourceType { get; set; }
    public int? AdvisorId { get; set; }
    public int? BasedOnPlanId { get; set; }
    public string? Rationale { get; set; }
    public string? Goals { get; set; }
    public required string Status { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? TargetDate { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? OutcomeNote { get; set; }
    public Student Student { get; set; } = null!;
    public AcademicRisk? Risk { get; set; }
    public AcademicWarning? Warning { get; set; }
    public Advisor? Advisor { get; set; }
    public ImprovementPlan? BasedOnPlan { get; set; }
    public ICollection<ImprovementPlan> DerivedPlans { get; set; } = new List<ImprovementPlan>();
    public ICollection<ImprovementPlanItem> Items { get; set; } = new List<ImprovementPlanItem>();
}

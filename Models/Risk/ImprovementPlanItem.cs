
using AcademicAdvisingProject.Models.Curriculum;
using AcademicAdvisingProject.Models.Academic;

namespace AcademicAdvising.Api.Domain.Risk;

public sealed class ImprovementPlanItem
{
    public int PlanItemId { get; set; }
    public int ImprovementPlanId { get; set; }
    public int? CourseId { get; set; }
    public required string ActionType { get; set; }
    public int? TargetSemesterId { get; set; }
    public string? ReasonText { get; set; }
    public string? ChangeType { get; set; }
    public ImprovementPlan ImprovementPlan { get; set; } = null!;
    public Course? Course { get; set; }
    public Semester? TargetSemester { get; set; }
}

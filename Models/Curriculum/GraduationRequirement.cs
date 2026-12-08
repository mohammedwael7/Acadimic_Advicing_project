namespace AcademicAdvisingProject.Models.Curriculum;

public class GraduationRequirement
{
    public int StudyPlanId { get; set; }
    public int CategoryId { get; set; }
    public short MinCredits { get; set; }

    public StudyPlan StudyPlan { get; set; } = null!; // 
    public RequirementCategory Category { get; set; } = null!;

}

namespace AcademicAdvisingProject.Models.Curriculum;

public class StudyPlanCourse
{
    public int StudyPlanId { get; set; }
    public int CourseId { get; set; }
    public int CategoryId { get; set; }
    public bool IsRequired { get; set; }
    public int? ElectiveGroupId { get; set; }
    public byte? RecommendedLevel { get; set; }
    public byte? RecommendedTerm { get; set; }
    public StudyPlan StudyPlan { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public RequirementCategory Category { get; set; } = null!;
    public PlanEkectiveGroup? ElectiveGroup { get; set; }



}

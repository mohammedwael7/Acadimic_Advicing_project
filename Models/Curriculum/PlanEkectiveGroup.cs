namespace AcademicAdvisingProject.Models.Curriculum;

public class PlanEkectiveGroup
{
    public int ElectiveGroupId { get; set; }
    public int StudyPlanId { get; set; }
    public required string NameAr { get; set; }
    public byte RequiredCredits { get; set; }
    public byte? RequiredCourses { get; set; }

    public StudyPlan StudyPlan { get; set; } = null!;
    public ICollection<StudyPlanCourse> Courses { get; set; } = new List<StudyPlanCourse>();
}

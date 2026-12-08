namespace AcademicAdvisingProject.Models.Curriculum;

public class RequirementCategory
{
    
    public int CategoryId { get; set; }
    public required string Code { get; set; }
    public required string NameAr { get; set; }
    public string? NameEn { get; set; }
    public byte DisplayOrder { get; set; }
    public ICollection<GraduationRequirement> Requirements { get; set; } = new List<GraduationRequirement>();

    public ICollection<StudyPlanCourse> Courses { get; set; } = new List<StudyPlanCourse>();
}

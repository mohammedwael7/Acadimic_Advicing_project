using AcademicAdvisingProject.Models.AuditedEntity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
namespace AcademicAdvisingProject.Models.Curriculum;

public class StudyPlan : AuditLog
{
    public int StudyPlanId { get; set; }
    public int ProgramId { get; set; }
    public int? DivisionId { get; set; }
    public int? PlanNameId { get; set; }
    public DateOnly EffectiveFromSemester { get; set; }
    public DateOnly? EffectiveToSemester { get; set; }
    public int? VersionNo { get; set; }
    public int? RegulationSetId { get; set; }
    public string Status { get; set; }
    public short TotalRequiredCredits { get; set; }

    public ICollection<PlanEkectiveGroup> ElectiveGroups { get; set; } = new List<PlanEkectiveGroup>();
    public ICollection<StudyPlanCourse> Courses { get; set; } = new List<StudyPlanCourse>();
    public ICollection<GraduationRequirement> GraduationRequirements { get; set; } = new List<GraduationRequirement>();
    public ICollection<StudentStudyPlan> Students { get; set; } = new List<StudentStudyPlan>();

}

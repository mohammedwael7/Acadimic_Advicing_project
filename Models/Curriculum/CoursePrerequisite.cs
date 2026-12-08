namespace AcademicAdvisingProject.Models.Curriculum;

public class CoursePrerequisite
{
    public int PrerequisiteId { get; set; }
    public int CourseId { get; set; }
    public int PrerequisiteCourseId { get; set; }
    public int EffectiveSemesterId { get; set; }
    public int? EffectiveToSemesterId { get; set; }
    public bool IsActive { get; set; } = true;

    public Course Course { get; set; } //navigation property to the course that has the prerequisite
}

using AcademicAdvisingProject.Models.Organization;

namespace AcademicAdvisingProject.Models.Curriculum;

public class Course
{
    public int CourseId { get; set; }
    public required string CourseCode { get; set; }
    public required string TitleAr { get; set; }
    public string? TitleEn { get; set; }
    public int CreditHours { get; set; }
    public string CourseScope { get; set; }

    public int LectureHours { get; set; }
    public short CourseLevel { get; set; }
    public int PracticalHours { get; set; }
    public short DefaultTermParity { get; set; }
    public int? DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;

    public Departments? Department { get; set; }//many to one 

    public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>();//one to many

    //?????? ?? ???? ????? 2  ????? ???????? ?? ?????? ????
    //public ICollection<CoursePrerequisite> RequiredFor { get; set; } = new List<CoursePrerequisite>();
    /**
     * builder.HasOne(p => p.Course)
       .WithMany(c => c.Prerequisites)
       .HasForeignKey(p => p.CourseId)
       .OnDelete(DeleteBehavior.Restrict);

builder.HasOne(p => p.PrerequisiteCourse)
       .WithMany()                       // ?? ??? collection
       .HasForeignKey(p => p.PrerequisiteCourseId)
       .OnDelete(DeleteBehavior.Restrict);

    db.CoursePrerequisites.Where(p => p.PrerequisiteCourseId == courseId)
     **/

}

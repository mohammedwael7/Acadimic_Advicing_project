using AcademicAdvisingProject.Models.Curriculum;

namespace AcademicAdvisingProject.Models.Academic
{
    public class CourseOffering
    {
        public int OfferingId { get; set; }
        public int CourseId { get; set; }
        public int SemesterId { get; set; }
        public int? PlannedSession { get; set; }
        public int? Capacity { get; set; }
        public bool IsActive { get; set; } = true; // Default value is true
        public bool SummaryOnlyForRetake { get; set; }
        public Course Course { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    }


}

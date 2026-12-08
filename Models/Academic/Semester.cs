using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.Academic
{
    public class Semester
    {
        public int SemesterId { get; set; }
        public required string AcademicYear { get; set; }
        public required string Term { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public required string Status { get; set; }
        public DateTime? ResultsLockedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<RegistrationPeriod> RegistrationPeriods { get; set; } = new List<RegistrationPeriod>();
        public ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Advising.CourseRecommendationSet> RecommendationSets { get; set; } = new List<Advising.CourseRecommendationSet>();
        public ICollection<Advising.AdvisingMeeting> AdvisingMeetings { get; set; } = new List<Advising.AdvisingMeeting>();
        public ICollection<GradePublication> GradePublications { get; set; } = new List<GradePublication>();
        public ICollection<Curriculum.CoursePrerequisite> PrerequisitesEffectiveFrom { get; set; } = new List<Curriculum.CoursePrerequisite>();
        public ICollection<Curriculum.CoursePrerequisite> PrerequisitesEffectiveTo { get; set; } = new List<Curriculum.CoursePrerequisite>();





    }
    
}

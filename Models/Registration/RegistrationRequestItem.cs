using AcademicAdvisingProject.Models.Advising;
using AcademicAdvisingProject.Models.Curriculum;

namespace AcademicAdvisingProject.Models.RegistrationAndEnrollment
{
    public class RegistrationRequestItem
    {
        public int ItemId { get; set; }
        public int RequestId { get; set; }//FK?RegistrationRequests 
        public int CourseId { get; set; }//FK?Courses 
        public int? SourceRecItemId { get; set; }//FK?CourseRecommendationItems
        public CourseRecommendationItem? SourceRecommendationItem { get; set; }// Navigation property to the associated CourseRecommendationItem
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public RegistrationRequest Request { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}




using AcademicAdvisingProject.Models.Academic;
using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.RegistrationAndEnrollment
{
    public class RuleOverride
    {
        public int OverrideId { get; set; }
        public int StudentId { get; set; }//FK?Students 
        public int SemesterId { get; set; }//FK?Semesters 
        public string RuleCode { get; set; }
        public string Reason { get; set; }
        public string DecisionRef { get; set; }
        public int GrantedByUserId { get; set; }//FK?Users
        public DateTime GrantedAt { get; set; } //SYSUTCDATETIME()
        public DateTime? ExpiresAt { get; set; }
        public required string Status { get; set; } // default : 'Active' 

        public Student Student { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
        public User GrantedByUser { get; set; } = null!;
    }
}
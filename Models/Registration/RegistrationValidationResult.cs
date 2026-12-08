using AcademicAdvisingProject.Models.Academic;
using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.RegistrationAndEnrollment
{
    public class RegistrationValidationResult
    {
        public long ValidationId {  get; set; }
        public int RequestId {  get; set; }   //FK?RegistrationRequests
        public int? ItemId {  get; set; }    //FK?RegistrationRequestItems
        public string RuleCode {  get; set; }
        public string Severity {  get; set; }
        public string Message {  get; set; }

        public DateTime ValidatedAt { get; set; }
        public RegistrationRequest Request { get; set; } = null!;
        public RegistrationRequestItem? Item { get; set; }
        public required string Status { get; set; }
        public Student? Student { get; set; }
        public Semester? Semester { get; set; }
        public User? GrantedByUser { get; set; }
    }
}

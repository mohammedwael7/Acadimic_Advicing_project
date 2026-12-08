using AcademicAdvisingProject.Models.IdentityAndAccess;


using System.Data;
using AcademicAdvisingProject.Models.RegistrationAndEnrollment;
using AcademicAdvisingProject.Models.Academic;
using AcademicAdvisingProject.Models.Curriculum;

public sealed class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public int? OfferingId { get; set; }
    public long? RegistrationRequestItemId { get; set; }
    public required string Status { get; set; }
    public string? GradeLetter { get; set; }
    public byte CreditHoursAtEnrollment { get; set; }
    public required string RegistrationMode { get; set; }
    public int RegisteredByUserId { get; set; }
    public int? OverrideId { get; set; }
    public decimal? PracticalScore { get; set; }
    public decimal? FinalWrittenScore { get; set; }
    public decimal? TotalScorePct { get; set; }
    public decimal? GradePoints { get; set; }
    public byte AttemptNo { get; set; }
    public DateTime? WithdrawnAt { get; set; }
    public DateTime? GradeEnteredAt { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Student Student { get; set; } = null!;
    public User RegisteredByUser { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public CourseOffering? Offering { get; set; }
    public GradeScale? GradeScale { get; set; }
    public RegistrationRequestItem? RegistrationRequestItem { get; set; }
    public RuleOverride? RuleOverride { get; set; }
    public ICollection<CourseWithdrawalRequest> WithdrawalRequests { get; set; } = new List<CourseWithdrawalRequest>();
}

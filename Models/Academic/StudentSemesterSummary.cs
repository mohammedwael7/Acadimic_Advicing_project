using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.Academic
{
    public class StudentSemesterSummary
    {
        public int SummaryId { get; set; }
        public int StudentId { get; set; }
        public int SemesterId { get; set; }
        public decimal? SemesterGpa { get; set; }
        public decimal? CumulativeGpa { get; set; }
        public short? TermAttemptedCredits { get; set; }
        public short? TermEarnedCredits { get; set; }
        public short? CumulativeEarnedCredits { get; set; }
        public byte? AcademicLevel { get; set; }
        public short? CumulativeAttemptedCredits { get; set; }
        public required string StandingCode { get; set; }
        public DateTime CalculatedAt { get; set; }
        public Student Student { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
        public AcademicStanding Standing { get; set; } = null!;
    }
}

using AcademicAdvisingProject.Models.IdentityAndAccess;
using AcademicAdvisingProject.Models.Organization;

namespace AcademicAdvisingProject.Models.Academic
{
    public class StudentProgramChoice
    {
        public int ChoiceId { get; set; }
        public int StudentId { get; set; }
        public int ProgramId { get; set; }
        public short PreferenceOrder { get; set; }
        public int Outcome { get; set; }
        public DateTime? decidedAt { get; set; }
        public Student Student { get; set; } = null!;
        public Programs Program { get; set; } = null!;
        public Semester RoundSemester { get; set; } = null!;

    }
}

using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.Curriculum
{
    public class StudentStudyPlan

    {
        public int StudentStudyPlanId { get; set; }
        public int StudentId { get; set; }
        public int StudyPlanId { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public Student Student { get; set; } = null!;
        public StudyPlan StudyPlan { get; set; } = null!;
    }
}

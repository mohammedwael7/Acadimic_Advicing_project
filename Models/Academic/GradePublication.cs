using AcademicAdvisingProject.Models.IdentityAndAccess;
using AcademicProgram = AcademicAdvisingProject.Models.Organization.Programs;
namespace AcademicAdvisingProject.Models.Academic
{
    public class GradePublication
    {
        public int PublicationId { get; set; }
        public int SemesterId { get; set; }
        public int? ProgramId { get; set; }
        public string ResultType { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }
        public int? PublishedByUserId { get; set; }
        public bool IsActive { get; set; }
        public Semester Semester { get; set; } = null!;
        public AcademicProgram? Program { get; set; }
        public User? PublishedByUser { get; set; }
    }

}




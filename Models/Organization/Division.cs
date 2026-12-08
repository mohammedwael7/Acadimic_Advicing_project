using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.Organization
{
    public class Division
    {
        public int DivisionId { get; set; }
        public required int Code { get; set; }
        public required string NameAr { get; set; }
        public string? NameEn { get; set; }
        public bool IsActive { get; set; }

        public ICollection<ProgramDivision> ProgramDivisions { get; set; } = new List<ProgramDivision>();//many to many
        public ICollection<Student> Students { get; set; } = new List<Student>();

    }
    public class ProgramDivision 
    {
        public int ProgramId { get; set; }
        public int DivisionId { get; set; }

        //many to many
        public Division Division { get; set; } 
        public Program Program { get; set; } 
    }
}

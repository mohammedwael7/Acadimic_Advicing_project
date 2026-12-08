using AcademicAdvisingProject.Models.AuditedEntity;
using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvisingProject.Models.Organization
{
    public class Programs : AuditLog
    {
        public int ProgramId { get; set; }
        public required int Code { get; set; }
        public required string NameAr { get; set; }
        public string? NameEn { get; set; }
        public required string programType{ get; set; }
        public bool IsActive { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();//?? ?????? ?? ???? ???????

        public ICollection<ProgramDivision> ProgramDivisions { get; set; } = new List<ProgramDivision>();//?? ?????? ?? ????? ??????


    }
}

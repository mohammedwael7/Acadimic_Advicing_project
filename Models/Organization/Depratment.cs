using AcademicAdvisingProject.Models.AuditedEntity;
using AcademicAdvisingProject.Models.Curriculum;
using AcademicAdvisingProject.Models.IdentityAndAccess;
using Microsoft.Identity.Client.NativeInterop;
namespace AcademicAdvisingProject.Models.Organization
{
    public class Departments : AuditLog

    {
        public int DepartmentId { get; set; }
        public required int Code { get; set; }//use required to make sure that the code is not null or empty in the creation of the department
        public  required string NameAr { get; set; }
        public string? NameEn { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt    { get; set; }

        public ICollection<Programs>? Programs { get; set; }= new List<Programs>();//?? ??? ?? ????? ?????? ??????
        public ICollection<Advisor> Advisors { get; set; } = new List<Advisor>();//?? ??? ?? ???????? ???????
        public ICollection<Course> Courses { get; set; } = new List<Course>();//?? ??? ?? ???? ?????? ??????

    }
}


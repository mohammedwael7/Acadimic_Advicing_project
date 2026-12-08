namespace AcademicAdvisingProject.Models.IdentityAndAccess
{
    public class Advisor
    {
        public int AdvisorId { get; set; }
        public int UserId { get; set; }
        public int DepartmentId { get; set; }
        public string? AcademicTitle { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<AdvisorAssignments> AdvisorAssignments { get; set; } = new List<AdvisorAssignments>(); //Navigation property for the one-to-many relationship with AdvisorAssignments

        public User User { get; set; } //Navigation property for the many-to-one relationship with User

    }
}

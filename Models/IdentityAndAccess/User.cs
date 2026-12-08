namespace AcademicAdvisingProject.Models.IdentityAndAccess
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        protected string PasswordHash { get; set; }
        public string FullNameAr { get; set; }
        public string? FullNameEn { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? EmailVerifiedAt { get; set; }
        public bool NotifyByEmail { get; set; }
        public bool MustChangePassword { get; set; }

        public short FailedLoginCount { get; set; }
        public DateTime? LockedUntil { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();//Navigation property for the many-to-many relationship with Role
        //Use Icollection instead of List to allow for lazy loading and change tracking in Entity Framework

        // ??? ?? ??? ??? ??? ????? ?? ???????? ??????? ???? ????? ??????

        public Student? Student { get; set; } //Navigation property for the one-to-one relationship with Student+
        public Advisor? Advisor { get; set; } //Navigation property for the one-to-one relationship with Advisor


    }
}

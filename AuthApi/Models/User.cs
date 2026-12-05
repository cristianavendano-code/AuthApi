namespace AuthApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public bool AccountLocked { get; set; } = true;
        public bool Enabled { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}

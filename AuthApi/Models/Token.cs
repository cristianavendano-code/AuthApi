namespace AuthApi.Models
{
    public class Token
    {
        public int Id { get; set; }
        public required string TokenString { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set;}
        public DateTime? ValidatedAt {  get; set; }
        public int UserId { get; set; }
        public required User User { get; set; }
    }
}

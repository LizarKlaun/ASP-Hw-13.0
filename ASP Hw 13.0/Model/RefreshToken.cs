using ASP_Hw_13._0.Data;

namespace ASP_Hw_13._0.Model
{
    public class RefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Token { get; set; } = string.Empty;
        public DateTime ExpireAtUtc { get; set; }
        public bool IsRevoke { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}

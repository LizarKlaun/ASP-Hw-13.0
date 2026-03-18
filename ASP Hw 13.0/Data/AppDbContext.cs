using System.Collections.Generic;
using ASP_Hw_13._0.Model;
using Microsoft.AspNetCore.Identity;

namespace ASP_Hw_13._0.Data
{
    public class AppDbContext : IdentityUser<Guid>
    {
        public static List<User> Users { get; set; } = new List<User>();
        public static List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}

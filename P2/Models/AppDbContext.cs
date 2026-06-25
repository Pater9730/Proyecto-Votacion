using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace P2.Models
{
    public class AppDbContext : IdentityDbContext<Usuario,Rol,int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Candidate> Candidatos { get; set; }
        public DbSet<Vote> Votos { get; set; }
        
    }
}

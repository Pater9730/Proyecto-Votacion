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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Un usuario solo puede tener un voto registrado.
            builder.Entity<Vote>()
                .HasIndex(v => v.UserId)
                .IsUnique();
        }

    }


}

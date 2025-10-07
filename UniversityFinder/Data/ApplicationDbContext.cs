using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityFinder.Models;

namespace UniversityFinder.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<University> Universities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);  // Important for Identity

            modelBuilder.Entity<University>(entity =>
            {
                entity.Property(u => u.Programs)
                      .HasConversion(
                          v => string.Join(';', v),
                          v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                      );
            });
        }
    }
}
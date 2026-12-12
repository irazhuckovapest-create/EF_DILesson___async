using EF_DILesson.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EF_DILesson
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Film> Films { get; set; }
        public DbSet<MovieComment> Comments { get; set; }

        public DbSet<MovieSession> MovieSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Film>()
                .HasMany(f => f.Comments)
                .WithOne(c => c.Film)
                .HasForeignKey(c => c.MovieId);
            modelBuilder.Entity<MovieSession>(e =>
            {
                e.HasOne(s => s.Film)
                 .WithMany(f => f.Sessions)
                 .HasForeignKey(s => s.MovieId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.Property(s => s.HallName).IsRequired().HasMaxLength(100);
                e.Property(s => s.Price).HasPrecision(10, 2);
            });
        }

    }
}
using Microsoft.EntityFrameworkCore;
using SzakdolgozatBackend.Models;

namespace SzakdolgozatBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options){ }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tool> Tools { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<ProjectImage> ProjectImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasKey(u => u.Username);

            modelBuilder.Entity<Project>()
                .HasOne(p => p.User)
                .WithMany(u => u.Projects)
                .HasForeignKey(p => p.Username)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.Category_id);

            modelBuilder.Entity<Rating>()
                .HasKey(r => new { r.Username, r.Project_id });

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany(u => u.GivenRatings)
                .HasForeignKey(r => r.Username);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Project)
                .WithMany(p => p.Ratings)
                .HasForeignKey(r => r.Project_id);

            modelBuilder.Entity<Material>()
                .HasOne(m => m.Project)
                .WithMany(p => p.Materials)
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tool>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tools)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectImage>()
                .HasOne(pi => pi.Project)
                .WithMany(p => p.Gallery)
                .HasForeignKey(pi => pi.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Kert" },
                new Category { Id = 2, Name = "Elektronika" },
                new Category { Id = 3, Name = "Faipar" },
                new Category { Id = 4, Name = "Dekoráció" },
                new Category { Id = 5, Name = "Egyéb" }
    );
        }
    }
}

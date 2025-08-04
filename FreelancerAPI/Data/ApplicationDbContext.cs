using Microsoft.EntityFrameworkCore;
using FreelancerAPI.Models;

namespace FreelancerAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Skillset> Skillsets { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
        public DbSet<UserSkillset> UserSkillsets { get; set; }
        public DbSet<UserHobby> UserHobbies { get; set; }
        public DbSet<Freelancer> Freelancers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure User-Skillset relationship
            modelBuilder.Entity<UserSkillset>()
                .HasKey(us => new { us.UserId, us.SkillsetId });

            modelBuilder.Entity<UserSkillset>()
                .HasOne(us => us.User)
                .WithMany(u => u.Skillsets)
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<UserSkillset>()
                .HasOne(us => us.Skillset)
                .WithMany(s => s.Users)
                .HasForeignKey(us => us.SkillsetId);

            // Configure User-Hobby relationship
            modelBuilder.Entity<UserHobby>()
                .HasKey(uh => new { uh.UserId, uh.HobbyId });

            modelBuilder.Entity<UserHobby>()
                .HasOne(uh => uh.User)
                .WithMany(u => u.Hobbies)
                .HasForeignKey(uh => uh.UserId);

            modelBuilder.Entity<UserHobby>()
                .HasOne(uh => uh.Hobby)
                .WithMany(h => h.Users)
                .HasForeignKey(uh => uh.HobbyId);
        }
    }
}
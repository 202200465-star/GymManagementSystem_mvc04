using GymManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Membership> Memberships { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Member - HealthRecord: One to One
            builder.Entity<Member>()
                .HasOne(m => m.HealthRecord)
                .WithOne(h => h.Member)
                .HasForeignKey<HealthRecord>(h => h.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Member - Booking: One to Many
            builder.Entity<Booking>()
                .HasOne(b => b.Member)
                .WithMany(m => m.Bookings)
                .HasForeignKey(b => b.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Session - Booking: One to Many
            builder.Entity<Booking>()
                .HasOne(b => b.Session)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.SessionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Member - Membership: One to Many
            builder.Entity<Membership>()
                .HasOne(ms => ms.Member)
                .WithMany(m => m.Memberships)
                .HasForeignKey(ms => ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Plan - Membership: One to Many
            builder.Entity<Membership>()
                .HasOne(ms => ms.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(ms => ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Trainer - Session: One to Many
            builder.Entity<Session>()
                .HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category - Session: One to Many
            builder.Entity<Session>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Sessions)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique Email / Phone
            builder.Entity<Member>()
                .HasIndex(m => m.Email)
                .IsUnique();

            builder.Entity<Member>()
                .HasIndex(m => m.Phone)
                .IsUnique();

            builder.Entity<Trainer>()
                .HasIndex(t => t.Email)
                .IsUnique();

            builder.Entity<Trainer>()
                .HasIndex(t => t.Phone)
                .IsUnique();

            // Plan price decimal(10,2)
            builder.Entity<Plan>()
                .Property(p => p.Price)
                .HasColumnType("decimal(10,2)");

            // Default dates
            builder.Entity<Member>()
                .Property(m => m.JoinDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Entity<Trainer>()
                .Property(t => t.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Entity<Booking>()
                .Property(b => b.BookingDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Entity<Membership>()
                .Property(m => m.StartDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Entity<Booking>()
                .Property(b => b.IsAttended)
                .HasDefaultValue(false);

            // Check constraints
            builder.Entity<Session>()
                .ToTable(t => t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] BETWEEN 1 AND 25"));

            builder.Entity<Session>()
                .ToTable(t => t.HasCheckConstraint("CK_Session_Date", "[EndDate] > [StartDate]"));

            builder.Entity<Plan>()
                .ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));

            // Seed Categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, CategoryName = "Cardio" },
                new Category { Id = 2, CategoryName = "Strength Training" },
                new Category { Id = 3, CategoryName = "Yoga" },
                new Category { Id = 4, CategoryName = "Boxing" },
                new Category { Id = 5, CategoryName = "CrossFit" },
                new Category { Id = 6, CategoryName = "Fitness" }
            );
        }
    }
}
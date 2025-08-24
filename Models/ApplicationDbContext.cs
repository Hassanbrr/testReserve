 
using Microsoft.EntityFrameworkCore;

namespace test.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet ها
        public DbSet<User> Users { get; set; }
        public DbSet<Field> Fields { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Contract> Contracts { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(u => u.Id);
                b.HasIndex(u => u.Email).IsUnique(false);
                b.Property(u => u.FullName).HasMaxLength(150);
                b.Property(u => u.PhoneNumber).HasMaxLength(20);
            });


            modelBuilder.Entity<Field>(b =>
            {
                b.HasKey(f => f.Id);
                b.Property(f => f.Name).HasMaxLength(100).IsRequired();
            });


            modelBuilder.Entity<Reservation>(b =>
            {
                b.HasKey(r => r.Id);
                b.HasOne(r => r.User).WithMany(u => u.Reservations).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.SetNull);
                b.HasOne(r => r.Field).WithMany(f => f.Reservations).HasForeignKey(r => r.FieldId).OnDelete(DeleteBehavior.Cascade).IsRequired(false);
                b.Property(r => r.PaymentStatus).HasMaxLength(20);
                b.HasIndex(r => new { r.StartTime, r.FieldId });
            });


            modelBuilder.Entity<Payment>(b =>
            {
                b.HasKey(p => p.Id);
                b.HasOne(p => p.Reservation).WithMany().HasForeignKey(p => p.ReservationId).OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<Contract>(b =>
            {
                b.HasKey(c => c.Id);
                b.HasOne(c => c.User).WithMany(u => u.Contracts).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.SetNull).IsRequired(false);
                b.HasOne(c => c.Field).WithMany(f => f.Contracts).HasForeignKey(c => c.FieldId).OnDelete(DeleteBehavior.Cascade);
                b.Property(c => c.DaysOfWeek).HasMaxLength(50);
            });
        }
    }
}


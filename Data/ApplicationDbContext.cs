using Microsoft.EntityFrameworkCore;
using Soqia_Application.Models;

namespace Soqia_Application.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
          : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Tank> Tanks { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<DeliveryTask> DeliveryTasks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tank>()
                .Property(t => t.PricePerBarrel)
                .HasPrecision(18, 2); // لتفادي التحذير

            modelBuilder.Entity<Tank>()
                .HasOne(t => t.Area)
                .WithMany(a => a.Tanks)
                .HasForeignKey(t => t.AreaId)
                .OnDelete(DeleteBehavior.Cascade); // حسب الحاجة
            modelBuilder.Entity<DeliveryTask>()
             .HasOne(dt => dt.Order)
             .WithMany(o => o.DeliveryTasks)
             .HasForeignKey(dt => dt.OrderId)
             .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeliveryTask>()
              .HasOne(dt => dt.Order)
              .WithMany(o => o.DeliveryTasks)
            .HasForeignKey(dt => dt.OrderId)
              .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

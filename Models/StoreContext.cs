using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Models
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Review { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Project.Models.Client> Client { get; set; } = default!;
        public DbSet<Project.Models.Admin> Admin { get; set; } = default!;
        public DbSet<Project.Models.Courier> Courier { get; set; } = default!;
        public DbSet<Project.Models.Bouquet> Bouquet { get; set; } = default!;
        public DbSet<Project.Models.Flower> Flower { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().Ignore("ClientUserId"); 
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.OrdersInternal)
                .HasForeignKey(o => o.ClientId);
        }
    }
}

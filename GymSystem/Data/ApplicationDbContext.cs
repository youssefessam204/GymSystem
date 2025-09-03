using GymSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<SubscriptionType> SubscriptionTypes { get; set; }  

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=DESKTOP-IBTV4OR\\MSSQLSERVER01;Database=GymSystem;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}

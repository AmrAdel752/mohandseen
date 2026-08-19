using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Mohandsen.Models;
using TestCoreApp.Models;

namespace Mohandsen.Data
{
    public class AppDbContext: IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Empolyee> Empolyees { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<PurchaesRequest> PurchaesRequests { get; set; }
        public DbSet<QuoteRequestItem> QuoteRequestItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>()
                .HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<PurchaesRequest>()
                .HasIndex(request => request.RequestNumber)
                .IsUnique()
                .HasFilter("[RequestNumber] IS NOT NULL");

            builder.Entity<PurchaesRequest>()
                .HasOne(request => request.CustomerUser)
                .WithMany()
                .HasForeignKey(request => request.CustomerUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<QuoteRequestItem>()
                .HasOne(item => item.PurchaesRequest)
                .WithMany(request => request.Items)
                .HasForeignKey(item => item.PurchaesRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<QuoteRequestItem>()
                .HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<QuoteRequestItem>()
                .Property(item => item.Quantity)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Review>()
                .HasOne(review => review.Product)
                .WithMany()
                .HasForeignKey(review => review.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}



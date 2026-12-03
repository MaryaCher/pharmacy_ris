using Pharmacy.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Pharmacy.Api.Data;

public class PharmacyContext : DbContext
{
    public PharmacyContext(DbContextOptions<PharmacyContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        
        mb.Entity<User>().HasIndex(u => u.Email).IsUnique();

        mb.Entity<Medicine>()
          .HasOne(m => m.Category)
          .WithMany(c => c.Medicines)
          .HasForeignKey(m => m.CategoryId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Supply>()
          .HasOne(s => s.Medicine)
          .WithMany(m => m.Supplies)
          .HasForeignKey(s => s.MedicineId)
          .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<Supply>()
          .HasOne(s => s.Supplier)
          .WithMany(sup => sup.Supplies)
          .HasForeignKey(s => s.SupplierId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Sale>()
          .HasOne(s => s.Medicine)
          .WithMany(m => m.Sales)
          .HasForeignKey(s => s.MedicineId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Sale>()
          .HasOne(s => s.User)
          .WithMany(u => u.Sales)
          .HasForeignKey(s => s.UserId)
          .OnDelete(DeleteBehavior.Restrict);
    }
}
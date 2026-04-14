using EmployeeImportTask.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeImportTask.Data;

public class AppDbContext: DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
  {
  }
  public DbSet<Employees> Employees => Set<Employees>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.Entity<Employees>(entity =>
    {
      entity.ToTable("Employees");

      entity.HasKey(e => e.Id);
      entity.Property(e => e.PayrollNumber).IsRequired();
      entity.Property(e => e.FirstName).IsRequired();
      entity.Property(e => e.Surname).IsRequired(false);
      entity.Property(e => e.DateOfBirth).IsRequired();
      entity.Property(e => e.TelephoneNumber).IsRequired(false);
      entity.Property(e => e.MobileNumber).IsRequired(false);
      entity.Property(e => e.Address).IsRequired();
      entity.Property(e => e.Address2).IsRequired(false);
      entity.Property(e => e.Postcode).IsRequired();
      entity.Property(e => e.Email).IsRequired();
      entity.Property(e => e.StartDate).IsRequired();
      entity.Property(e => e.ImportBatchId).IsRequired();

      entity.HasIndex(e => e.PayrollNumber).IsUnique();
      entity.HasIndex(e => e.Email).IsUnique();
      entity.HasIndex(e => e.FirstName).IsUnique(false);
    });
  }

}

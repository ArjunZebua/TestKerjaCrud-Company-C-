using Microsoft.EntityFrameworkCore;
using CompanyApp.Models.DB;

namespace CompanyApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CompanyModel> Companies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CompanyModel>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.ToTable("Companies");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("CompanyId");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("CompanyName");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Address)
                    .HasMaxLength(200);

                entity.Property(e => e.Phone)
                    .HasMaxLength(20);

                entity.Property(e => e.EstablishedDate)
                    .HasColumnType("date");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()"); // ✅ SQL Server pakai GETDATE()

                entity.HasIndex(e => e.Name)
                    .HasDatabaseName("IX_Companies_Name");

                entity.HasIndex(e => e.Email)
                    .HasDatabaseName("IX_Companies_Email")
                    .IsUnique();

                entity.HasIndex(e => e.IsActive)
                    .HasDatabaseName("IX_Companies_IsActive");
            });

            // saya buat company dummy sebagai contoh
            modelBuilder.Entity<CompanyModel>().HasData(
                new CompanyModel
                {
                    Id = 1,
                    Name = "Tech Solutions Inc",
                    Email = "contact@techsolutions.com",
                    Address = "123 Tech Street, Silicon Valley",
                    Phone = "+1-555-0101",
                    EstablishedDate = new DateTime(2010, 1, 15),
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new CompanyModel
                {
                    Id = 2,
                    Name = "Global Innovations Ltd",
                    Email = "info@globalinnovations.com",
                    Address = "456 Innovation Ave, New York",
                    Phone = "+1-555-0102",
                    EstablishedDate = new DateTime(2015, 6, 20),
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}

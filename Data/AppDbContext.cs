using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("students");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(e => e.Creator)
                  .WithMany(u => u.Students)
                  .HasForeignKey(e => e.CreatedBy)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        var dataBuilder = modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "Hiren Vaidya",
                Email = "hirenvaidya82001@gmail.com",
                PasswordHash = "$2a$11$Hdqn1pKdvS3GBpr53cUVeuikKwBjVnTEYgNKc24HfH8MyTTOyHtk.",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0)
            },
            new User
            {
                Id = 2,
                Name = "Neha Vaidya",
                Email = "neha36@gamil.com",
                PasswordHash = "$2a$11$Hdqn1pKdvS3GBpr53cUVeuikKwBjVnTEYgNKc24HfH8MyTTOyHtk.",
                CreatedAt = new DateTime(2026, 24, 5, 2026, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 24, 5, 2026, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 3,
                Name = "Harshvi Sharma",
                Email = "harshvi@gmail.com",
                PasswordHash = "$2a$11$Hdqn1pKdvS3GBpr53cUVeuikKwBjVnTEYgNKc24HfH8MyTTOyHtk.",
                CreatedAt = new DateTime(2026, 24, 5, 2026, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 24, 5, 2026, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}

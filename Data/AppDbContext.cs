using Microsoft.EntityFrameworkCore;
using SmartOJT.API.Models;

namespace SmartOJT.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        // Seed demo accounts for all 6 roles (Password: SmartOJT@123)
        var defaultHash = BCrypt.Net.BCrypt.HashPassword("SmartOJT@123");
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Nguyễn Văn An (Student)", Email = "student@smartojt.edu.vn", PasswordHash = defaultHash, Role = UserRole.Student, IsActive = true },
            new User { Id = 2, FullName = "Trần Thị Bình (Company Rep)", Email = "company@smartojt.edu.vn", PasswordHash = defaultHash, Role = UserRole.CompanyRep, IsActive = true },
            new User { Id = 3, FullName = "Lê Hoàng Cường (Mentor)", Email = "mentor@smartojt.edu.vn", PasswordHash = defaultHash, Role = UserRole.Mentor, IsActive = true },
            new User { Id = 4, FullName = "Phạm Minh Đức (Lecturer)", Email = "lecturer@smartojt.edu.vn", PasswordHash = defaultHash, Role = UserRole.Lecturer, IsActive = true },
            new User { Id = 5, FullName = "Võ Thị Hạnh (OJT Coordinator)", Email = "coordinator@smartojt.edu.vn", PasswordHash = defaultHash, Role = UserRole.OjtCoordinator, IsActive = true },
            new User { Id = 6, FullName = "System Administrator", Email = "admin@smartojt.edu.vn", PasswordHash = defaultHash, Role = UserRole.Administrator, IsActive = true }
        );
    }
}

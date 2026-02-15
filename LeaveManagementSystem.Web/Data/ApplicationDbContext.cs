using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "6441fb64-444a-4957-baa1-a815961ac4c2",
                Name = "Employee",
                NormalizedName = "EMPLOYEE",
                ConcurrencyStamp = "6441fb64-444a-4957-baa1-a815961ac4c2"
            },
            new IdentityRole
            {
                Id = "3d2411e7-f01a-40aa-b6ad-d35fbaa7d649",
                Name = "Supervisor",
                NormalizedName = "SUPERVISOR",
                ConcurrencyStamp = "3d2411e7-f01a-40aa-b6ad-d35fbaa7d649"
            },
            new IdentityRole
            {
                Id = "38ce2b4f-4556-4d40-b23c-ad12f1359f59",
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR",
                ConcurrencyStamp = "38ce2b4f-4556-4d40-b23c-ad12f1359f59"
            }
        );

        builder.Entity<ApplicationUser>().HasData(new ApplicationUser
        {
            Id = "81612f16-ffe9-4a98-a512-a76ac4b35908",
            Email = "admin@localhost.com",
            NormalizedEmail = "ADMIN@LOCALHOST.COM",
            NormalizedUserName = "ADMIN@LOCALHOST.COM",
            UserName = "admin@localhost.com",
            EmailConfirmed = true,
            PasswordHash = "AQAAAAIAAYagAAAAEAECcJjUvhdvskpgDR97FZOr1eGljthB1gSRSb6I1v1ReFC6RINMy7qQ46QdGr03QQ==",
            SecurityStamp = "STATIC_SECURITY_STAMP",
            ConcurrencyStamp = "81612f16-ffe9-4a98-a512-a76ac4b35908",
            FirstName = "Default",
            LastName = "Admin",
            DateOfBirth = new DateOnly(2001,09,23)
        });

        builder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string>
            {
                RoleId = "38ce2b4f-4556-4d40-b23c-ad12f1359f59",
                UserId = "81612f16-ffe9-4a98-a512-a76ac4b35908"
            }
        );
    }

    public DbSet<LeaveType> LeaveTypes { get; set; }
}
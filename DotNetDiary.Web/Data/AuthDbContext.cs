using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DotNetDiary.Web.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);

        //    //Seed Roles (User, Admin and SuperAdmin)
        //    var adminRoleId = "bad2289e-8aad-4faa-b38d-19779e206cb0";
        //    var superadminRoleId = "d9213808-dc5d-41d4-946a-65d42279df91";
        //    var userRoleId = "ec1d2010-0cc0-4e78-8e68-c20a6913b5db";
        //    var roles = new List<IdentityRole>
        //    {
        //        new IdentityRole
        //        {
        //            Name = "Admin",
        //            NormalizedName = "Admin",
        //            Id = adminRoleId,
        //            ConcurrencyStamp = adminRoleId
        //        },
        //         new IdentityRole
        //        {
        //            Name = "SuperAdmin",
        //            NormalizedName = "SuperAdmin",
        //            Id = superadminRoleId,
        //            ConcurrencyStamp = superadminRoleId
        //        },

        //             new IdentityRole
        //        {
        //            Name = "User",
        //            NormalizedName = "User",
        //            Id = userRoleId,
        //            ConcurrencyStamp = userRoleId
        //        }
        //    };

        //    builder.Entity<IdentityRole>().HasData(roles);

        //    //Seed SuperAdminUser
        //    var superAdminId = "6f4df62e-bf02-4524-af3d-f18f3dbc5fba";
        //    var superAdminUser = new IdentityUser
        //    {
        //        UserName = "superadmin@dotnetdiary.com",
        //        Email = "superadmin@dotnetdiary.com",
        //        NormalizedEmail = "superadmin@dotnetdiary.com".ToUpper(),
        //        NormalizedUserName = "superadmin@dotnetdiary.com".ToUpper(),
        //        Id = superAdminId
        //    };
        //    superAdminUser.PasswordHash = new PasswordHasher<IdentityUser>()
        //        .HashPassword(superAdminUser, "SuperAdmin@123");
        //    builder.Entity<IdentityUser>().HasData(superAdminUser);
        //    //Add all roles to superadminiuser
        //    var superAdminRoles = new List<IdentityUserRole<string>>
        //    {
        //        new IdentityUserRole<string>
        //        {
        //            RoleId = adminRoleId,
        //            UserId = superAdminId,
        //        },
        //        new IdentityUserRole<string>
        //        {
        //            RoleId = superadminRoleId,
        //            UserId = superAdminId,
        //        },
        //        new IdentityUserRole<string>
        //        {
        //            RoleId = userRoleId,
        //            UserId = superAdminId,
        //        }
        //    };

        //    builder.Entity<IdentityUserRole<string>>().HasData(superAdminRoles);
        //}

    }

}
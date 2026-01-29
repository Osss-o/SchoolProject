using Domain;
using Domain.Entities;
using Domain.Entities.Enum;
using Infrastructure.Context;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Data
{
    public class UserSeedData
    {
        public static async Task SeedAsync(SchoolProjectDbContext context)
        {
            if (!context.Users.Any())
            {
                context.Roles.AddRange(
                     new Role { Name = RoleConst.Admin_Role, Code = RoleEnum.Admin },
                     new Role { Name = RoleConst.Teacher_Role, Code = RoleEnum.Teacher },
                     new Role { Name = RoleConst.Student_Role, Code = RoleEnum.Student },
                     new Role { Name = RoleConst.Parent_Role, Code = RoleEnum.Parent }
                 );
                await context.SaveChangesAsync();
            }
            if (!context.Users.Any())
            {
                var passwordHasher = new PasswordHasher<User>();
                var adminRoleId = context.Roles.First(r => r.Code == RoleEnum.Admin).Id;
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@School.com",
                    PhoneNumber = "1234567890",
                    RoleId = adminRoleId,
                    Gender = GenderEnum.Male,
                };
                admin.Password = passwordHasher.HashPassword(admin, "Admin@123");
                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}

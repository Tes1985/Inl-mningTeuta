using Microsoft.AspNetCore.Identity;
using uppgift.Entity;

namespace uppgift.Data;

public static class Seed
{
    public static async Task SeedData(DataContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (!userManager.Users.Any())
        {

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            var user = new User
            {
                FirstName = "Teuta",
                LastName = "Shabani",
                Email = "teutaShabani@gmail.com",
                UserName = "Admin"
            };

            await userManager.CreateAsync(user, "Teuta123!");
            await userManager.AddToRoleAsync(user, "Admin");
            await context.SaveChangesAsync();
        }

        return;
    }

}

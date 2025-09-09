
using Microsoft.AspNetCore.Identity;
namespace BoyinaSruthi_Preptest__Wipro_NGA_.Net_Fullstack_Angular_.Seed
{
    public class IdentitySeeder
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;
        public IdentitySeeder(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public async Task SeedAsync()
        {
            string[] roles = new[] { "Admin", "User" };
            foreach(var r in roles)
            {
                if (!await _roleManager.RoleExistsAsync(r))
                    await _roleManager.CreateAsync(new IdentityRole(r));
            }
            var adminEmail = "admin@example.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = "admin", Email = adminEmail, EmailConfirmed = true };
                await _userManager.CreateAsync(adminUser, "Admin@123");
                await _userManager.AddToRoleAsync(adminUser, "Admin");
            }
            var userEmail = "user1@example.com";
            var normalUser = await _userManager.FindByEmailAsync(userEmail);
            if (normalUser == null)
            {
                normalUser = new IdentityUser { UserName = "User1", Email = userEmail, EmailConfirmed = true };
                await _userManager.CreateAsync(normalUser, "User@123");
                await _userManager.AddToRoleAsync(normalUser, "User");
            }
        }
    }
}

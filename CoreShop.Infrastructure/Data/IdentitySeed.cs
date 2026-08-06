using Microsoft.AspNetCore.Identity;

namespace CoreShop.Infrastructure.Data
{
    public static class IdentitySeed
    {
        private static readonly string[] Roles = { "Admin", "Customer" };

        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }
        }
    }
}

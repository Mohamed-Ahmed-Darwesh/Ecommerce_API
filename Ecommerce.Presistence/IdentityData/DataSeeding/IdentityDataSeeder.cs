using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Persistence.IdentityData.DataSeeding
{
    public class IdentityDataSeeder : IDataInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeeder> _logger;

        public IdentityDataSeeder(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManager, ILogger<IdentityDataSeeder> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task Initialize()
        {
            try 
            {
                if (!_roleManager.Roles.Any()) 
                {
                      await _roleManager.CreateAsync(new IdentityRole("Admin"));
                        await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!_userManager.Users.Any())
                {
                    var User01 = new ApplicationUser
                    {
                        UserName = "MohamedAhmed",
                        Email = "example1@gmail.com",
                        DisplayName = "Mohamed Ahmed",
                        PhoneNumber = "123456"
                    };
                    var User02 = new ApplicationUser
                    {
                        UserName = "SalmaAmr",
                        Email = "example2@gmail.com",
                        DisplayName = "Salma Amr",
                        PhoneNumber = "456653"
                    };
                    await _userManager.CreateAsync(User01, "Pa$$w0rd");
                    await _userManager.CreateAsync(User02, "Pa$$w0rd");
                    await _userManager.AddToRoleAsync(User01, "Admin");
                    await _userManager.AddToRoleAsync(User02, "SuperAdmin");
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "An error occurred while seeding identity data.");
            }
        }
    }
}

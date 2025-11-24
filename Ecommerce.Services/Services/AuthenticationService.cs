using Ecommerce.Domain.Entities.IdentityModule;
using Ecommerce.Services.Exceptions;
using Ecommerce.ServicesAbstraction.Services;
using Ecommerce.Shared.CommonExceptions;
using Ecommerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;

        public AuthenticationService(UserManager<ApplicationUser> userManager , IConfiguration configuration)
        {
            this.userManager = userManager;
            this.configuration = configuration;
        }
        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO)
        {
            var User = await userManager.FindByEmailAsync(loginDTO.Email);
            if (User == null)
                return Error.InvalidCredentials("User.InvalidCredentials");
            var isPasswordValid = await userManager.CheckPasswordAsync(User, loginDTO.Password);
            if (!isPasswordValid)
                return Error.InvalidCredentials("User.InvalidCredentials");
            var Token = await CreateTokenAsynce(User);
            return new UserDTO(User.DisplayName, User.Email!, Token);
        }

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
        {
            var User = new ApplicationUser
            {
                UserName = registerDTO.UserName,
                DisplayName = registerDTO.DisplayName,
                Email = registerDTO.Email,
                PhoneNumber = registerDTO.PhoneNumber
            };
            var Result = await userManager.CreateAsync(User, registerDTO.Password);
            if (Result.Succeeded)
            {
                var Token = await CreateTokenAsynce(User);
                return new UserDTO(User.DisplayName, User.Email!, Token);
            }
                return Result.Errors.Select(E => Error.Validation(E.Code, E.Description)).ToList();
        }
        public async Task<string> CreateTokenAsynce(ApplicationUser user)
        {
            // Token (Claims,Roles,SecretKey,Credintials,SecurityKey)
            var Claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email,user.Email!),
                new Claim(JwtRegisteredClaimNames.Name,user.UserName!)
            };
            var roles = await userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var SeceretKey = configuration["JWTOptions:SecretKey"];
            var SecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SeceretKey));
            var Credintials = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);
            var TokenDescriptor = new JwtSecurityToken(
                issuer: configuration["JWTOptions:issuer"],
                audience: configuration["JWTOptions:audience"],
                claims: Claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: Credintials);
            return new JwtSecurityTokenHandler().WriteToken(TokenDescriptor);
        }

        public async Task<Result<UserDTO>> FindUserByEmail(string userEmail)
        {
            var user = await userManager.FindByEmailAsync(userEmail);
            if (user is null)
                Error.NotFound("User.NotFound", $"No user found with email {userEmail}");
            return new UserDTO(user.DisplayName, user.Email!, await CreateTokenAsynce(user));
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            return user != null;
        }

    }
}
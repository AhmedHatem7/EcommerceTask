using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Data;
using Ecommerce.DAL.Models;
using Ecommerce.DAL.Models.Authantication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace Ecommerce.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly AppDBContext _context;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            AppDBContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _context = context;
        }

        // Register
        public async Task<string> RegisterAsync(string fullName, string email, string password)
        {
            var userExists = await _userManager.FindByEmailAsync(email);
            if (userExists != null)
                return "User already exists!";

            var user = new ApplicationUser
            {
                UserName = fullName,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                return string.Join("; ", result.Errors.Select(e => e.Description));

            return "User created successfully!";
        }

        // Login
        public async Task<LoginDto> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, password))
                return null;

            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            // Add Refresh Token
            user.refreshTokens ??= new();
            user.refreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new LoginDto
            {
                Token = token,
                RefreshToken = refreshToken.Token,
                ExpiresOn = refreshToken.ExpiresOn
            };
        }

        // Refresh Token
        public async Task<LoginDto> RefreshTokenAsync(string refreshToken)
        {
            var user = await _context.Users
                .Include(u => u.refreshTokens)
                .FirstOrDefaultAsync(u => u.refreshTokens.Any(t => t.Token == refreshToken));

            if (user == null) return null;

            var existingToken = user.refreshTokens.FirstOrDefault(t => t.Token == refreshToken);
            if (existingToken == null || !existingToken.IsActive)
                return null;

            // generate new JWT + refresh
            var newJwt = GenerateJwtToken(user);
            var newRefresh = GenerateRefreshToken();

            existingToken.RevokeOn = DateTime.UtcNow;
            user.refreshTokens.Add(newRefresh);

            await _context.SaveChangesAsync();

            return new LoginDto
            {
                Token = newJwt,
                RefreshToken = newRefresh.Token,
                ExpiresOn = newRefresh.ExpiresOn
            };
        }

        // Revoke Refresh Token
        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken, string userId)
        {
            var user = await _context.Users
                .Include(u => u.refreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return false;

            var token = user.refreshTokens.FirstOrDefault(t => t.Token == refreshToken);
            if (token == null || !token.IsActive) return false;

            token.RevokeOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Helpers
        private string GenerateJwtToken(ApplicationUser user)
        {
            var jwtSettings = _configuration.GetSection("JWT");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["ValidIssuer"],
                audience: jwtSettings["ValidAudience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private RefreshToken GenerateRefreshToken()
        {
            return new RefreshToken
            {
                Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                ExpiresOn = DateTime.UtcNow.AddDays(7),
                CreatedOn = DateTime.UtcNow
            };
        }
    }
}

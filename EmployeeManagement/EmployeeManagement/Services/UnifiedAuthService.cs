using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagement.Services
{
    public class UnifiedAuthService : IUnifiedAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UnifiedAuthService> _logger;

        public UnifiedAuthService(
            ApplicationDbContext context,
            IConfiguration configuration,
            ILogger<UnifiedAuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<AuthResponseDto?> LoginAsync(string email, string password)
        {
            try
            {
                email = email.ToLower().Trim();


                var projectAdmin = await _context.ProjectAdmins
                    .FirstOrDefaultAsync(x => x.Email.ToLower() == email);

                if (projectAdmin != null)
                    return await HandleProjectAdminLogin(projectAdmin, password);

                var admin = await _context.Admins
                    .FirstOrDefaultAsync(x => x.Email.ToLower() == email);

                if (admin != null)
                    return await HandleAdminLogin(admin, password);

                var employee = await _context.Employees
                    .Include(e => e.Department)
                    .FirstOrDefaultAsync(x => x.Email.ToLower() == email);

                if (employee != null)
                    return await HandleEmployeeLogin(employee, password);

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for email: {Email}", email);
                throw;
            }
        }

        private async Task<AuthResponseDto?> HandleProjectAdminLogin(ProjectAdmin user, string password)
        {
            if (!PasswordHasher.VerifyPassword(password, user.Password))
                return null;

            if (PasswordHasher.NeedsRehash(user.Password))
            {
                user.Password = PasswordHasher.HashPassword(password);
                await _context.SaveChangesAsync();
            }

            return await GenerateAuthResponse(
                user.Id,
                user.Email,
                user.Name,
                "ProjectAdmin",
                user.Role,
                "Administrator",
                user.ProfileImageUrl
            );
        }

        private async Task<AuthResponseDto?> HandleAdminLogin(Admin user, string password)
        {
            if (!PasswordHasher.VerifyPassword(password, user.Password))
                return null;

            if (PasswordHasher.NeedsRehash(user.Password))
            {
                user.Password = PasswordHasher.HashPassword(password);
                await _context.SaveChangesAsync();
            }

            return await GenerateAuthResponse(
                user.Id,
                user.Email,
                user.Name,
                "Admin",
                user.Role,
                "Administrator"
            );
        }

        private async Task<AuthResponseDto?> HandleEmployeeLogin(Employee user, string password)
        {
            if (string.IsNullOrEmpty(user.Password))
                return null;

            if (!PasswordHasher.VerifyPassword(password, user.Password))
                return null;

            if (PasswordHasher.NeedsRehash(user.Password))
            {
                user.Password = PasswordHasher.HashPassword(password);
                await _context.SaveChangesAsync();
            }

            return await GenerateAuthResponse(
                user.Id,
                user.Email,
                user.Name,
                "Employee",
                user.Role,
                null,
                user.ProfileImageUrl
            );
        }

        private async Task<AuthResponseDto> GenerateAuthResponse(
            int id,
            string email,
            string name,
            string userType,
            string role,
            string? designation = null,
            string? profileUrl = null)
        {
            var accessToken = GenerateAccessToken(id, email, name, userType, role);
            var refreshToken = GenerateRefreshToken();

            await SaveRefreshTokenAsync(id, refreshToken, userType);

            return new AuthResponseDto
            {
                Status = "success",
                Message = "login successful",
                Data = new AuthDataDto
                {
                    EmployeeId = id.ToString(),
                    Name = name,
                    Email = email,
                    Role = role,
                    Designation = designation,
                    ProfileUrl = profileUrl,
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresIn = 3600
                }
            };
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken && rt.ExpiresAt > DateTime.UtcNow);

            if (storedToken == null)
                return null;

            _context.RefreshTokens.Remove(storedToken);

            return storedToken.UserType switch
            {
                "Admin" => await RefreshAdmin(storedToken),
                "ProjectAdmin" => await RefreshProjectAdmin(storedToken),
                "Employee" => await RefreshEmployee(storedToken),
                _ => null
            };
        }

        private async Task<AuthResponseDto?> RefreshAdmin(RefreshToken token)
        {
            var admin = await _context.Admins.FindAsync(token.UserId);
            if (admin == null) return null;

            return await GenerateAuthResponse(admin.Id, admin.Email, admin.Name, "Admin", admin.Role, "Administrator");
        }

        private async Task<AuthResponseDto?> RefreshProjectAdmin(RefreshToken token)
        {
            var user = await _context.ProjectAdmins.FindAsync(token.UserId);
            if (user == null || !user.IsActive) return null;

            return await GenerateAuthResponse(user.Id, user.Email, user.Name, "ProjectAdmin", user.Role, "Administrator", user.ProfileImageUrl);
        }

        private async Task<AuthResponseDto?> RefreshEmployee(RefreshToken token)
        {
            var user = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == token.UserId);

            if (user == null) return null;

            return await GenerateAuthResponse(user.Id, user.Email, user.Name, "Employee", user.Role, null, user.ProfileImageUrl);
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (token == null)
                return false;

            _context.RefreshTokens.Remove(token);
            await _context.SaveChangesAsync();

            return true;
        }

        private string GenerateAccessToken(int userId, string email, string name, string userType, string? role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, name),
                new Claim("UserType", userType)
            };

            if (!string.IsNullOrEmpty(role))
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var bytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        private async Task SaveRefreshTokenAsync(int userId, string token, string userType)
        {
            _context.RefreshTokens.Add(new RefreshToken
            {
                UserId = userId,
                Token = token,
                UserType = userType,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            await _context.SaveChangesAsync();
        }
    }
}
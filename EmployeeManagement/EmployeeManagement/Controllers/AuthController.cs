using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
   
        private readonly IUnifiedAuthService _unifiedAuthService;

        public AuthController( IUnifiedAuthService unifiedAuthService)
        {
            _unifiedAuthService = unifiedAuthService;
        }

        /// <summary>
        /// Unified login endpoint for both Admin and Employee
        /// POST /api/auth/unified-login
        /// Checks both Admins and Employees tables
        /// </summary>
        [HttpPost("unified-login")]
        public async Task<IActionResult> UnifiedLogin([FromBody] UnifiedLoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new AuthResponseDto
                {
                    Status = "error",
                    Message = "Invalid request data"
                });
            }

            var result = await _unifiedAuthService.LoginAsync(loginDto.Email, loginDto.Password);

            if (result == null)
            {
                return Unauthorized(new AuthResponseDto
                {
                    Status = "error",
                    Message = "Invalid email or password"
                });
            }

            return Ok(result);
        }

        /// <summary>
        /// Refresh access token using refresh token
        /// POST /api/auth/refresh
        /// </summary>
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new AuthResponseDto
                {
                    Status = "error",
                    Message = "Refresh token is required"
                });
            }

            var result = await _unifiedAuthService.RefreshTokenAsync(request.RefreshToken);

            if (result == null)
            {
                return Unauthorized(new AuthResponseDto
                {
                    Status = "error",
                    Message = "Invalid or expired refresh token"
                });
            }

            return Ok(result);
        }

        /// <summary>
        /// Unified logout endpoint
        /// POST /api/auth/unified-logout
        /// </summary>
        [HttpPost("unified-logout")]
        [Authorize]
        public async Task<IActionResult> UnifiedLogout([FromBody] RefreshTokenRequestDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new
                {
                    status = "error",
                    message = "Refresh token is required"
                });
            }

            var result = await _unifiedAuthService.LogoutAsync(request.RefreshToken);

            if (!result)
            {
                return BadRequest(new
                {
                    status = "error",
                    message = "Invalid refresh token or already logged out"
                });
            }

            return Ok(new
            {
                status = "success",
                message = "Logout successful"
            });
        }
    }

    public class RefreshTokenRequestDto
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}


using Microsoft.AspNetCore.Mvc;
using WebApiDotnet.Models;
using WebApiDotnet.DTOs;
using WebApiDotnet.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    /// <summary>
    /// Authentication and account management endpoints: register, login, refresh tokens, logout, password reset and email confirmation.
    /// </summary>
    public class AuthController : ControllerBase
    {
        private readonly Context _context;
        private readonly JwtService _jwtService;
        private readonly RefreshTokenService _refreshTokenService;
        private readonly IEmailService _emailService;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthController(Context context, JwtService jwtService, RefreshTokenService refreshTokenService, IEmailService emailService)
        {
            _context = context;
            _jwtService = jwtService;
            _refreshTokenService = refreshTokenService;
            _emailService = emailService;
            _passwordHasher = new PasswordHasher<User>();
        }

        /// <summary>
        /// Register a new user account.
        /// </summary>
        /// <param name="dto">Registration data.</param>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password) || string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Username, email and password are required.");

            var exists = await _context.Users.AnyAsync(u => u.UserName == dto.UserName || u.Email == dto.Email);
            if (exists)
                return BadRequest("User with the same username or email already exists.");

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email
                ,Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);
            var refresh = await _refreshTokenService.CreateRefreshTokenAsync(user);

            var result = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Token = token
            };

            return Ok(new { user = result, refreshToken = refresh.Token });
        }

        /// <summary>
        /// Authenticate a user and issue access & refresh tokens.
        /// </summary>
        /// <param name="dto">Login credentials (username/email and password).</param>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserNameOrEmail) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Username/email and password are required.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserNameOrEmail || u.Email == dto.UserNameOrEmail);
            if (user == null)
                return Unauthorized("Invalid credentials.");

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (verify != PasswordVerificationResult.Success)
                return Unauthorized("Invalid credentials.");

            var token = _jwtService.GenerateToken(user);
            var refresh = await _refreshTokenService.CreateRefreshTokenAsync(user);

            var result = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Token = token
            };

            return Ok(new { user = result, refreshToken = refresh.Token });
        }

        /// <summary>
        /// Refresh access token using a valid refresh token.
        /// </summary>
        /// <param name="dto">Refresh request with refresh token.</param>
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] WebApiDotnet.DTOs.Auth.RefreshRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return BadRequest("Refresh token is required.");

            var existing = await _refreshTokenService.GetValidTokenAsync(dto.RefreshToken);
            if (existing == null)
                return Unauthorized("Invalid or expired refresh token.");

            var user = existing.User;
            var newAccess = _jwtService.GenerateToken(user);
            // revoke old and create new
            await _refreshTokenService.RevokeTokenAsync(existing);
            var newRefresh = await _refreshTokenService.CreateRefreshTokenAsync(user);

            return Ok(new WebApiDotnet.DTOs.Auth.RefreshResponseDto { AccessToken = newAccess, RefreshToken = newRefresh.Token });
        }

        /// <summary>
        /// Logout and revoke the provided refresh token.
        /// </summary>
        /// <param name="dto">Refresh token wrapper.</param>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] WebApiDotnet.DTOs.Auth.RefreshRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return BadRequest("Refresh token is required.");

            var existing = await _refreshTokenService.GetValidTokenAsync(dto.RefreshToken);
            if (existing != null)
            {
                await _refreshTokenService.RevokeTokenAsync(existing);
            }
            return Ok();
        }

        /// <summary>
        /// Initiate forgot-password flow by generating a password-reset token and emailing the user.
        /// </summary>
        /// <param name="dto">Forgot password request containing the user's email.</param>
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] WebApiDotnet.DTOs.Auth.ForgotPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return Ok(); // do not reveal user existence

            var token = System.Guid.NewGuid().ToString("N");
            var prt = new WebApiDotnet.Models.PasswordResetToken
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                UserId = user.Id
            };
            _context.PasswordResetTokens.Add(prt);
            await _context.SaveChangesAsync();

            var resetLink = $"/auth/reset-password?token={token}"; // In real app include full URL
            await _emailService.SendEmailAsync(user.Email, "Password reset", $"Use this link to reset your password: {resetLink}");

            return Ok();
        }

        /// <summary>
        /// Reset a user's password using a valid reset token.
        /// </summary>
        /// <param name="dto">Reset token and new password.</param>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] WebApiDotnet.DTOs.Auth.ResetPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token) || string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest("Token and new password are required.");

            var prt = await _context.PasswordResetTokens.Include(p => p.User).FirstOrDefaultAsync(p => p.Token == dto.Token && !p.IsUsed && p.ExpiresAt > DateTime.UtcNow);
            if (prt == null)
                return BadRequest("Invalid or expired token.");

            var user = prt.User;
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
            prt.IsUsed = true;
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Confirm a user's email using a confirmation token.
        /// </summary>
        /// <param name="dto">Email confirmation token payload.</param>
        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] WebApiDotnet.DTOs.Auth.ConfirmEmailDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token))
                return BadRequest("Token is required.");

            var ect = await _context.EmailConfirmationTokens.Include(e => e.User).FirstOrDefaultAsync(e => e.Token == dto.Token && !e.IsUsed && e.ExpiresAt > DateTime.UtcNow);
            if (ect == null)
                return BadRequest("Invalid or expired token.");

            ect.IsUsed = true;
            // In a full implementation, set a flag on User e.g., EmailConfirmed = true
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}

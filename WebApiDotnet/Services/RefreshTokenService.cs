using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.Models;

namespace WebApiDotnet.Services
{
    public class RefreshTokenService
    {
        private readonly Context _context;

        public RefreshTokenService(Context context)
        {
            _context = context;
        }

        public async Task<RefreshToken> CreateRefreshTokenAsync(User user, int daysValid = 7)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var rt = new RefreshToken
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(daysValid),
                UserId = user.Id
            };
            _context.RefreshTokens.Add(rt);
            await _context.SaveChangesAsync();
            return rt;
        }

        public async Task<RefreshToken?> GetValidTokenAsync(string token)
        {
            return await _context.RefreshTokens.Include(r => r.User).FirstOrDefaultAsync(r => r.Token == token && !r.IsRevoked && r.ExpiresAt > DateTime.UtcNow);
        }

        public async Task RevokeTokenAsync(RefreshToken token)
        {
            token.IsRevoked = true;
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAllForUserAsync(int userId)
        {
            var tokens = _context.RefreshTokens.Where(r => r.UserId == userId && !r.IsRevoked);
            await tokens.ForEachAsync(t => t.IsRevoked = true);
            await _context.SaveChangesAsync();
        }
    }
}

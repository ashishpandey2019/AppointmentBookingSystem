using AppointmentBookingSystem.Data;
using AppointmentBookingSystem.Entities;

namespace AppointmentBookingSystem.Repositories
{
    public interface IRefreshTokenRepository : IRepository<RefreshToken>
    {
        Task<RefreshToken?> GetValidTokenAsync(string token);
        Task RevokeTokenAsync(int tokenId);
        Task RevokeAllUserTokensAsync(int userId);
    }

    public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<RefreshToken?> GetValidTokenAsync(string token)
        {
            return await Task.FromResult(_dbSet.FirstOrDefault(rt =>
                rt.Token == token &&
                !rt.IsRevoked &&
                rt.ExpiryDate > DateTime.UtcNow));
        }

        public async Task RevokeTokenAsync(int tokenId)
        {
            var token = await GetByIdAsync(tokenId);
            if (token != null)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
                Update(token);
                await SaveChangesAsync();
            }
        }

        public async Task RevokeAllUserTokensAsync(int userId)
        {
            var tokens = await Task.FromResult(_dbSet.Where(rt => rt.UserId == userId && !rt.IsRevoked).ToList());
            foreach (var token in tokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
                Update(token);
            }
            await SaveChangesAsync();
        }
    }
}


using Hotelmanagement.api.Data;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.api.Repositories.Repositories;

public class RefreshTokenRepo : IRefreshTokenRepo
{
    private readonly AppDbContext _context;

    public RefreshTokenRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
    }

    public async Task AddAsync(RefreshToken refreshToken)
    {
        await _context.RefreshTokens.AddAsync(refreshToken);
        await _context.SaveChangesAsync();
    }

    public async Task RotateAsync(
        RefreshToken oldToken,
        RefreshToken newToken)
    {
        oldToken.RevokedAt = DateTime.UtcNow;

        await _context.RefreshTokens.AddAsync(newToken);

        // Both changes are saved together.
        await _context.SaveChangesAsync();
    }
    public async Task RevokeAsync(RefreshToken refreshToken)
    {
        refreshToken.RevokedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }
}

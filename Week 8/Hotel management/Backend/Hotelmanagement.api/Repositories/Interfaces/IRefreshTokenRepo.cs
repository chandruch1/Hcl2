
using Hotelmanagement.api.Model;

namespace Hotelmanagement.api.Repositories.Interfaces;

public interface IRefreshTokenRepo
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
    Task AddAsync(RefreshToken refreshToken);
    Task RotateAsync(
        RefreshToken oldToken,
        RefreshToken newToken
    );
    Task RevokeAsync(RefreshToken refreshToken);
}

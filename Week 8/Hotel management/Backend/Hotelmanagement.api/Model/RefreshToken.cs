namespace Hotelmanagement.api.Model;
public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    // Store the HASH of the refresh token, not the original token
    public string TokenHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public User User { get; set; } = null!;
}


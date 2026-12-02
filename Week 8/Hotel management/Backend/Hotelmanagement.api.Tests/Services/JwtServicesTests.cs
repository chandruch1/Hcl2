using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Hotelmanagement.api.Tests.Services;

public class JwtServicesTests
{
    [Fact]
    public void GenerateToken_ContainsUserClaimsAndConfiguration()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-signing-key-with-at-least-32-characters",
                ["Jwt:Issuer"] = "hotel-management-tests",
                ["Jwt:Audience"] = "hotel-management-clients"
            })
            .Build();
        var user = new User { Id = 12, Email = "admin@example.com", Role = Role.Admin };
        var service = new JwtServices(configuration);

        // Act
        var tokenString = service.GenerateToken(user);

        // Assert
        var token = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);
        Assert.Equal("hotel-management-tests", token.Issuer);
        Assert.Contains("hotel-management-clients", token.Audiences);
        Assert.Equal(user.Id.ToString(), token.Claims.Single(claim => claim.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal(user.Email, token.Claims.Single(claim => claim.Type == ClaimTypes.Email).Value);
        Assert.Equal(user.Role.ToString(), token.Claims.Single(claim => claim.Type == ClaimTypes.Role).Value);
        Assert.True(token.ValidTo > DateTime.UtcNow);
    }

    [Fact]
    public void GenerateToken_ThrowsWhenSigningKeyIsMissing()
    {
        // Arrange
        var service = new JwtServices(new ConfigurationBuilder().Build());
        var user = new User { Email = "user@example.com" };

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => service.GenerateToken(user));
    }
}

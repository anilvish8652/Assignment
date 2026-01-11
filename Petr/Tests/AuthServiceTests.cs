using Xunit;
using Moq;
using Petr.Services;
using Petr.Data;
using Petr.Models;
using FluentAssertions;

namespace Petr.Tests
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task AuthenticateAsync_WithValidCredentials_ReturnsTokens()
        {
            var user = new User { Id = Guid.NewGuid(), Username = "test", PasswordHash = "" };
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetByUsernameAsync("test")).ReturnsAsync(user);

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, "pass");

            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { { "JwtSettings:Secret", "TestSecretDontUseInProd" }, { "ConnectionStrings:DefaultConnection", "" } }).Build();

            var svc = new AuthService(mockRepo.Object, config, hasher);
            var (access, refresh) = await svc.AuthenticateAsync("test", "pass");
            access.Should().NotBeNullOrEmpty();
            refresh.Should().NotBeNullOrEmpty();
        }
    }
}
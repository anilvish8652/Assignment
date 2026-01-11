using Petr.Models;

namespace Petr.Services
{
    public interface IAuthService
    {
        Task<(string accessToken, string refreshToken)> AuthenticateAsync(string username, string password);
        Task<(string accessToken, string refreshToken)> RefreshTokenAsync(string refreshToken);
    }
}
using Petr.Data;
using Petr.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Petr.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        private readonly Microsoft.AspNetCore.Identity.IPasswordHasher<User> _passwordHasher;

        public AuthService(IUserRepository userRepo, IConfiguration config, Microsoft.AspNetCore.Identity.IPasswordHasher<User> passwordHasher)
        {
            _userRepo = userRepo;
            _config = config;
            _passwordHasher = passwordHasher;
        }

        public async Task<(string accessToken, string refreshToken)> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user == null)
                throw new Exception("Invalid credentials");

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verify == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
                throw new Exception("Invalid credentials");

            var access = GenerateAccessToken(user);
            var refresh = Guid.NewGuid().ToString();

            await SaveRefreshTokenAsync(user.Id, refresh);

            return (access, refresh);
        }

        public async Task<(string accessToken, string refreshToken)> RefreshTokenAsync(string refreshToken)
        {
            var stored = await GetRefreshTokenAsync(refreshToken);
            if (stored == null || stored.Revoked || stored.ExpiresAt < DateTime.UtcNow)
                throw new Exception("Invalid refresh token");

            var user = await _userRepo.GetByIdAsync(stored.UserId);
            if (user == null) throw new Exception("Invalid refresh token");

            // rotate
            stored.Revoked = true;
            await RevokeRefreshTokenAsync(stored.Id);

            var newAccess = GenerateAccessToken(user);
            var newRefresh = Guid.NewGuid().ToString();
            await SaveRefreshTokenAsync(user.Id, newRefresh);
            return (newAccess, newRefresh);
        }

        private string GenerateAccessToken(User user)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var secret = jwtSettings.GetValue<string>("Secret") ?? "ReplaceThisWithASecureKey";
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user.Username), new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()) }),
                Expires = DateTime.UtcNow.AddMinutes(15),
                SigningCredentials = creds
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private SqlConnection GetConnection() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        private async Task SaveRefreshTokenAsync(Guid userId, string token)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.SAVETOKEN, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Token", token);
                cmd.Parameters.AddWithValue("@ExpiresAt", DateTime.UtcNow.AddDays(7));
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }


        private async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.GET_TOKEN, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Token", token);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new RefreshToken
                    {
                        Id = reader.GetGuid(0),
                        UserId = reader.GetGuid(1),
                        Token = reader.GetString(2),
                        ExpiresAt = reader.GetDateTime(3),
                        CreatedAt = reader.GetDateTime(4),
                        Revoked = reader.GetBoolean(5)
                    };
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }


        private async Task RevokeRefreshTokenAsync(Guid id)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.REVOKETOKE, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
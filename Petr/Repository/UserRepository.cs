using Petr.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Petr.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration _config;
        public UserRepository(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task CreateAsync(User user)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand("USP_SAVE_USER_RECORDS", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand("USP_UPDATE_USER_STATUS", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }


        public async Task<List<User>> GetAllAsync()
        {
            var list = new List<User>();
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.FETCHUSER, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new User
                    {
                        Id = reader.GetGuid(0),
                        Username = reader.GetString(1),
                        Email = reader.GetString(2),
                        PasswordHash = reader.GetString(3),
                        CreatedAt = reader.GetDateTime(4)
                    });
                }
            }
            catch (Exception ex)
            {

                throw null; ;
            }

            return list;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            try
            {

            using var conn = GetConnection();
            using var cmd = new SqlCommand(Petr_Consent.USP_GET_USER_ID_USER, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Username", DBNull.Value);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetGuid(0),
                    Username = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                };
            }
            return null;
            }
            catch (Exception ex)
            {
                throw null;
            }

        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            try
            {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(Petr_Consent.USP_GET_USER_ID_USER, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", DBNull.Value);
            cmd.Parameters.AddWithValue("@Username", username);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetGuid(0),
                    Username = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                };
            }
            }
            catch (Exception ex)
            {
                throw null;
            }
            return null;
        }


        public async Task UpdateAsync(User user)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.UPDATE_RECORDS, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", user.Id);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw null;
            }
        }


        public async Task AssignRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.INSERTROD, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@RoleId", roleId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw null;
            }
        }

    }
}
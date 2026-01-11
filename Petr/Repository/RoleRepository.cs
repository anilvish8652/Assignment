using Petr.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Petr.Data
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IConfiguration _config;
        public RoleRepository(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task CreateAsync(Role role)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.CREATEROLE, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", role.Id);
                cmd.Parameters.AddWithValue("@Name", role.Name);
                cmd.Parameters.AddWithValue("@Description", role.Description);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                throw null;
            }
        }


        public async Task DeleteAsync(Guid id)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.UPDATSTATUSEROLE, conn);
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


        public async Task<List<Role>> GetAllAsync()
        {
            var list = new List<Role>();

            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.GETDETAILS, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new Role
                    {
                        Id = reader.GetGuid(0),
                        Name = reader.GetString(1),
                        Description = reader.GetString(2)
                    });
                }
            }
            catch (Exception ex)
            {
                throw null;
            }

            return list;
        }


        public async Task<Role?> GetByIdAsync(Guid id)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.GETROLE, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Role
                    {
                        Id = reader.GetGuid(0),
                        Name = reader.GetString(1),
                        Description = reader.GetString(2)
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                throw null;
            }
        }


        public async Task<Role?> GetByNameAsync(string name)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.GETROLE, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", name);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Role
                    {
                        Id = reader.GetGuid(0),
                        Name = reader.GetString(1),
                        Description = reader.GetString(2)
                    };
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Role role)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new SqlCommand(Petr_Consent.UPDATEROLE, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", role.Id);
                cmd.Parameters.AddWithValue("@Name", role.Name);
                cmd.Parameters.AddWithValue("@Description", role.Description);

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
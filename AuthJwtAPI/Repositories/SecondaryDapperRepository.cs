using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AuthJwtAPI.Repositories
{
    public class SecondaryDapperRepository : ISecondaryDapperRepository
    {
        private readonly IConfiguration _config;

        public SecondaryDapperRepository(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection Connection()
            => new SqlConnection(_config.GetConnectionString("SecondaryConnection"));

        public async Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, DynamicParameters parameters = null)
        {
            using var conn = Connection();
            return await conn.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<T> QuerySingleAsync<T>(string storedProcedure, DynamicParameters parameters = null)
        {
            using var conn = Connection();
            return await conn.QuerySingleOrDefaultAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> ExecuteAsync(string storedProcedure, DynamicParameters parameters = null)
        {
            using var conn = Connection();
            return await conn.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }
    }
}

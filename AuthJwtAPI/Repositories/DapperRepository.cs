using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AuthJwtAPI.Repositories
{
    public class DapperRepository : IDapperRepository
    {
        private readonly IConfiguration _config;

        public DapperRepository(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection Connection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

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



        /*public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
        {
            using var conn = Connection;
            return await conn.QueryAsync<T>(sql, param);
        }

        public async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object param = null)
        {
            using var conn = Connection;
            return await conn.QueryFirstOrDefaultAsync<T>(sql, param);
        }

        public async Task<int> ExecuteAsync(string sql, object param = null)
        {
            using var conn = Connection;
            return await conn.ExecuteAsync(sql, param);
        }*/
    }
}

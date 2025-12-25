using Dapper;

namespace AuthJwtAPI.Repositories
{
    public interface ISecondaryDapperRepository
    {
        Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, DynamicParameters parameters = null);
        Task<T> QuerySingleAsync<T>(string storedProcedure, DynamicParameters parameters = null);
        Task<int> ExecuteAsync(string storedProcedure, DynamicParameters parameters = null);
    }
}

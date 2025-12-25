namespace AuthJwtAPI.Services
{
    public interface IJwtService
    {
        string GenerateToken(string username, int userId, string userCat);
    }
}

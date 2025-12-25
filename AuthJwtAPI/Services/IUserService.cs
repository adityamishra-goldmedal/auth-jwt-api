using AuthJwtAPI.DTOs;

namespace AuthJwtAPI.Services
{
    public interface IUserService
    {
        Task<string> Login(LoginRequest request);
    }
}

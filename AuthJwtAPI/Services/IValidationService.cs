using AuthJwtAPI.Models;

namespace AuthJwtAPI.Services
{
    public interface IValidationService
    {
        Task<ApiResponse<UserOtherDto>> ValidateOtherUserAsync(ValidationOtherAction request);
    }
}

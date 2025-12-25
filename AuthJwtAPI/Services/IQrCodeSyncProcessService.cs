using AuthJwtAPI.Models;

namespace AuthJwtAPI.Services
{
    public interface IQrCodeSyncProcessService
    {
        Task<ApiResponse<QrDetail>> GetQrDetailByQRCodeAsync(string qrCode);
    }
}

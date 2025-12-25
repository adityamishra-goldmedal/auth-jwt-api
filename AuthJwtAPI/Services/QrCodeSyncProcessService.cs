using AuthJwtAPI.Models;
using AuthJwtAPI.Repositories;
using Azure.Core;
using Dapper;

namespace AuthJwtAPI.Services
{
    public class QrCodeSyncProcessService : IQrCodeSyncProcessService
    {
        private readonly ISecondaryDapperRepository _repository;
        private readonly IJwtService _jwtService;
        public QrCodeSyncProcessService(ISecondaryDapperRepository repository, IJwtService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        /// <summary>
        /// QR code के आधार पर details fetch करता है
        /// </summary>
        /// <param name="qrCode">QR code string</param>
        /// <returns>ApiResponse में QR details</returns>
        public async Task<ApiResponse<QrDetail>> GetQrDetailByQRCodeAsync(string qrCode)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@QrCode", qrCode);

                // Stored procedure call using Dapper
                var qrDetail = await _repository.QuerySingleAsync<dynamic>("GetQRCodeSyncDetails", parameters);
       
                if (qrDetail == null)
                {
                    return new ApiResponse<QrDetail>
                    {
                        Result = false,
                        Message = "QR Code not found",
                        Data = null
                    };
                }
                //Prepare DTO
                // MANUAL MAPPING
                var dto = new QrDetail
                {
                    ProductType = qrDetail.ProductType,
                    QCGID = Convert.ToInt32(qrDetail.QCGID),
                    QCGDID = Convert.ToInt32(qrDetail.QCGDID),
                    CreatedDate = qrDetail.createdt,
                    QRCodeData = qrDetail.QRCode,
                    QRCountData = Convert.ToInt32(qrDetail.QRCountData),
                    VendorId = Convert.ToInt32(qrDetail.VendorId),
                    UserEmailid = qrDetail.UserEmail,
                    ItemId = Convert.ToInt32(qrDetail.OItemId),
                    QRDetailsCount = Convert.ToInt32(qrDetail.QGDCount),
                    GMQRCount = Convert.ToInt32(qrDetail.GMQDCount),
                    Warehouse = qrDetail.WarehouseName,
                    InWarehouse = qrDetail.InWarehouseName,
                    Status = qrDetail.Status,
                    RequestNo = qrDetail.RequestNo,
                    ModifyDate = qrDetail.ModifyDate
                };

                return new ApiResponse<QrDetail>
                {
                    Result = true,
                    Message = "QR Code details retrieved successfully",
                    Data = dto
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<QrDetail>
                {
                    Result = false,
                    Message = $"Error: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}

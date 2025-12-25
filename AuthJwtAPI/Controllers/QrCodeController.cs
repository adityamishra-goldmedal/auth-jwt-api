using AuthJwtAPI.Models;
using AuthJwtAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthJwtAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QrCodeController : ControllerBase
    {
        private readonly IQrCodeSyncProcessService _validationService;
        public QrCodeController(IQrCodeSyncProcessService validationService)
        {
            _validationService = validationService;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("GetQrDetail")]
        public async Task<IActionResult> GetQrDetail([FromBody] QrCodeRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<QrDetail>
                {
                    Result = false,
                    Message = "Please input QR code",
                    Data = null
                });

            var result = await _validationService.GetQrDetailByQRCodeAsync(request.QrCode);
            return Ok(result);
        }
    }
}

using AuthJwtAPI.Models;
using AuthJwtAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using static Azure.Core.HttpHeader;

namespace AuthJwtAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValidationOthersController : ControllerBase
    {
        private readonly IValidationService _validationService;

        public ValidationOthersController(IValidationService validationService)
        {
            _validationService = validationService;
        }

        [HttpPost("ValidateOtherUser")]
        public async Task<IActionResult> ValidateOtherUser([FromBody] ValidationOtherAction request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<object> { Result = false, Message = "Please input details" });

            var result = await _validationService.ValidateOtherUserAsync(request);
            return Ok(result);
        }
    }
}

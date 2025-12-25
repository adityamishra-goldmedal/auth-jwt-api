using AuthJwtAPI.Repositories;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthJwtAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IDapperRepository _repo;

        public ProductController(IDapperRepository repo)
        {
            _repo = repo;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _repo.QueryAsync<dynamic>("sp_Product_GetAll");
            return Ok(products);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(dynamic model)
        {
            var p = new DynamicParameters();
            p.Add("@Name", (string)model.Name);
            p.Add("@Price", (decimal)model.Price);

            await _repo.ExecuteAsync("sp_Product_Create", p);

            return Ok("Created");
        }
    }
}

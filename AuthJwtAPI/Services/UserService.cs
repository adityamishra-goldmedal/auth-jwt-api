using AuthJwtAPI.DTOs;
using AuthJwtAPI.Models;
using AuthJwtAPI.Repositories;
using Dapper;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthJwtAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IDapperRepository _repo;
        private readonly IConfiguration _config;

        public UserService(IDapperRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public async Task<string> Login(LoginRequest request)
        {
            var p = new DynamicParameters();
            p.Add("@Username", request.Username);
            p.Add("@Password", request.Password);

            var user = await _repo.QuerySingleAsync<User>("sp_User_Login", p);

            if (user == null)
                return null;

            return GenerateToken(user);
        }

        private string GenerateToken(User user)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
             };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _config["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

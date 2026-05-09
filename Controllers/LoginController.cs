using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentManagementSystem.DTOs;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginUserDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Login data is required!"
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.Username))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Username is required!"
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.Password))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Password is required!"
                    });
                }

                if (dto.Username != "admin" || dto.Password != "admin123")
                {
                    return Unauthorized(new
                    {
                        Success = false,
                        Message = "Invalid username or password!"
                    });
                }

                var token = GenerateToken();

                return Ok(new
                {
                    Success = true,
                    Message = "Login successful!",
                    Token = token
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        private string GenerateToken()
        {
            try
            {
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

                var creds = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
            new Claim(ClaimTypes.Name, "admin"),
            new Claim(ClaimTypes.Role, "Admin")
        };

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds);

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while generating token: " + ex.Message);
            }
        }

    }
}
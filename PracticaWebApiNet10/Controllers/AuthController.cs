using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PracticaWebApiNet10.Models;


namespace PracticaWebApiNet10.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            string? rol = null;

            if (request.Usuario == "admin" && request.Password == "1234")
            {
                rol = "Admin";
            }
            else if (request.Usuario == "cliente" && request.Password == "1234")
            {
                rol = "Usuario";
            }

            if (rol is null)
            {
                return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });
            }

            var jwt = _config.GetSection("Jwt");
            var clave = jwt["Key"]
                ?? throw new InvalidOperationException("Falta Jwt:Key en la configuración.");

            var firma = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, request.Usuario),
                new Claim(ClaimTypes.Role, rol),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: firma);

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });

        }
        }
    }

using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FastParking.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;

        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerarToken(
            int idUsuario,
            string nombre,
            string correo,
            string rol)
        {

            var claims = new[]
            {
                new Claim("IdUsuario", idUsuario.ToString()),
                new Claim(ClaimTypes.Name,nombre),
                new Claim(ClaimTypes.Email,correo),
                new Claim(ClaimTypes.Role,rol)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credenciales =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token =
                new JwtSecurityToken(

                    issuer: _configuration["Jwt:Issuer"],

                    audience: _configuration["Jwt:Audience"],

                    claims: claims,

                    expires: DateTime.Now.AddHours(2),

                    signingCredentials: credenciales
                );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
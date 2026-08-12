using FastParking.Interfaces;
using FastParking.Data;
using FastParking.DTOs.Auth;
using FastParking.Helpers;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class AuthService : IAuthService
    {
        private readonly FastParkingContext _context;
        private readonly JwtHelper _jwtHelper;

        public AuthService(FastParkingContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<LoginResponseDTO?> Login(LoginDTO loginDTO)
        {
            // IMPORTANTE:
            // Ya NO se filtra por Contrasena en la consulta SQL,
            // porque ahora la contraseña se guarda hasheada y no
            // se puede comparar directamente con "=".
            //
            // Primero se busca al usuario solo por correo, y
            // luego se verifica la contraseña con BCrypt.

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u =>
                    u.Correo == loginDTO.Correo &&
                    u.Activo);

            if (usuario == null)
                return null;

            bool contrasenaValida;

            try
            {
                contrasenaValida = BCrypt.Net.BCrypt.Verify(
                    loginDTO.Contrasena,
                    usuario.Contrasena);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // La contraseña en la BD todavía está en texto
                // plano (no migrada). Se compara directo como
                // respaldo, para no dejar a nadie fuera mientras
                // se corre el script de migración.
                contrasenaValida = usuario.Contrasena == loginDTO.Contrasena;
            }

            if (!contrasenaValida)
                return null;

            string token = _jwtHelper.GenerarToken(
                usuario.IdUsuario,
                usuario.Nombre,
                usuario.Correo,
                usuario.Rol!.Nombre);

            return new LoginResponseDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre + " " + usuario.Apellido,
                Correo = usuario.Correo,
                Rol = usuario.Rol.Nombre,
                Token = token
            };
        }
    }
}
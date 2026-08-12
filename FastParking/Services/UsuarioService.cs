using FastParking.Data;
using FastParking.DTOs.Usuario;
using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly FastParkingContext _context;

        public UsuarioService(FastParkingContext context)
        {
            _context = context;
        }

        public async Task<List<UsuarioDTO>> ObtenerTodos()
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .Select(u => new UsuarioDTO
                {
                    IdUsuario = u.IdUsuario,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    Telefono = u.Telefono!,
                    Correo = u.Correo,
                    Rol = u.Rol!.Nombre,
                    Activo = u.Activo
                })
                .ToListAsync();
        }

        public async Task<UsuarioDTO?> ObtenerPorId(int id)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .Where(u => u.IdUsuario == id)
                .Select(u => new UsuarioDTO
                {
                    IdUsuario = u.IdUsuario,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    Telefono = u.Telefono!,
                    Correo = u.Correo,
                    Rol = u.Rol!.Nombre,
                    Activo = u.Activo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<UsuarioDTO?> Crear(CrearUsuarioDTO dto)
        {
            bool existeCorreo = await _context.Usuarios
                .AnyAsync(u => u.Correo == dto.Correo);

            if (existeCorreo)
                return null;

            Usuario usuario = new Usuario
            {
                IdRol = dto.IdRol,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono,
                Correo = dto.Correo,

                // La contraseña se guarda hasheada
                Contrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena),

                Activo = true,
                FechaRegistro = DateTime.Now
            };

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            var rol = await _context.Roles
                .FirstAsync(r => r.IdRol == usuario.IdRol);

            return new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Telefono = usuario.Telefono!,
                Correo = usuario.Correo,
                Rol = rol.Nombre,
                Activo = usuario.Activo
            };
        }

        public async Task<bool> Editar(int id, CrearUsuarioDTO dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return false;

            bool correoRepetido = await _context.Usuarios.AnyAsync(u =>
                u.Correo == dto.Correo &&
                u.IdUsuario != id);

            if (correoRepetido)
                return false;

            usuario.IdRol = dto.IdRol;
            usuario.Nombre = dto.Nombre;
            usuario.Apellido = dto.Apellido;
            usuario.Telefono = dto.Telefono;
            usuario.Correo = dto.Correo;

            // Si el administrador deja el campo de contraseña en
            // blanco al editar, NO se sobreescribe la contraseña
            // actual. Si escribe una nueva, se hashea antes de
            // guardarla.
            if (!string.IsNullOrWhiteSpace(dto.Contrasena))
            {
                usuario.Contrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return false;

            usuario.Activo = false;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Activar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return false;

            usuario.Activo = true;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
using FastParking.Data;
using FastParking.DTOs.Vehiculo;
using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly FastParkingContext _context;

        public VehiculoService(FastParkingContext context)
        {
            _context = context;
        }

        public async Task<List<VehiculoDTO>> ObtenerTodos()
        {
            return await _context.Vehiculos
                .Include(v => v.Usuario)
                .Include(v => v.Marca)
                .Include(v => v.TipoPlaca)
                .Select(v => new VehiculoDTO
                {
                    IdVehiculo = v.IdVehiculo,
                    IdUsuario = v.IdUsuario,
                    Propietario = v.Usuario!.Nombre + " " + v.Usuario.Apellido,
                    Marca = v.Marca!.Nombre,
                    TipoPlaca = v.TipoPlaca!.Nombre,
                    Modelo = v.Modelo,
                    Color = v.Color,
                    Anio = v.Anio,
                    Placas = v.Placas,
                    Caracteristicas = v.Caracteristicas,
                    Activo = v.Activo
                })
                .ToListAsync();
        }

        public async Task<VehiculoDTO?> ObtenerPorId(int id)
        {
            return await _context.Vehiculos
                .Include(v => v.Usuario)
                .Include(v => v.Marca)
                .Include(v => v.TipoPlaca)
                .Where(v => v.IdVehiculo == id)
                .Select(v => new VehiculoDTO
                {
                    IdVehiculo = v.IdVehiculo,
                    IdUsuario = v.IdUsuario,
                    Propietario = v.Usuario!.Nombre + " " + v.Usuario.Apellido,
                    Marca = v.Marca!.Nombre,
                    TipoPlaca = v.TipoPlaca!.Nombre,
                    Modelo = v.Modelo,
                    Color = v.Color,
                    Anio = v.Anio,
                    Placas = v.Placas,
                    Caracteristicas = v.Caracteristicas,
                    Activo = v.Activo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<VehiculoDTO>> ObtenerPorUsuario(int idUsuario)
        {
            return await _context.Vehiculos
                .Include(v => v.Usuario)
                .Include(v => v.Marca)
                .Include(v => v.TipoPlaca)
                .Where(v => v.IdUsuario == idUsuario)
                .Select(v => new VehiculoDTO
                {
                    IdVehiculo = v.IdVehiculo,
                    IdUsuario = v.IdUsuario,
                    Propietario = v.Usuario!.Nombre + " " + v.Usuario.Apellido,
                    Marca = v.Marca!.Nombre,
                    TipoPlaca = v.TipoPlaca!.Nombre,
                    Modelo = v.Modelo,
                    Color = v.Color,
                    Anio = v.Anio,
                    Placas = v.Placas,
                    Caracteristicas = v.Caracteristicas,
                    Activo = v.Activo
                })
                .ToListAsync();
        }

        public async Task<VehiculoDTO?> Crear(CrearVehiculoDTO dto)
        {
            bool placasExistentes = await _context.Vehiculos
                .AnyAsync(v => v.Placas == dto.Placas);

            if (placasExistentes)
                return null;

            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == dto.IdUsuario && u.Activo);

            if (!usuarioExiste)
                return null;

            bool marcaExiste = await _context.Marcas
                .AnyAsync(m => m.IdMarca == dto.IdMarca);

            if (!marcaExiste)
                return null;

            bool tipoPlacaExiste = await _context.TiposPlaca
                .AnyAsync(tp => tp.IdTipoPlaca == dto.IdTipoPlaca);

            if (!tipoPlacaExiste)
                return null;

            Vehiculo vehiculo = new Vehiculo
            {
                IdUsuario = dto.IdUsuario,
                IdMarca = dto.IdMarca,
                IdTipoPlaca = dto.IdTipoPlaca,
                Modelo = dto.Modelo,
                Color = dto.Color,
                Anio = dto.Anio,
                Placas = dto.Placas,
                Caracteristicas = dto.Caracteristicas,
                Activo = true,
                FechaRegistro = DateTime.Now
            };

            _context.Vehiculos.Add(vehiculo);

            await _context.SaveChangesAsync();

            return await ObtenerPorId(vehiculo.IdVehiculo);
        }

        public async Task<bool> Editar(int id, CrearVehiculoDTO dto)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);

            if (vehiculo == null)
                return false;

            bool placasDuplicadas = await _context.Vehiculos
                .AnyAsync(v => v.Placas == dto.Placas &&
                               v.IdVehiculo != id);

            if (placasDuplicadas)
                return false;

            vehiculo.IdMarca = dto.IdMarca;
            vehiculo.IdTipoPlaca = dto.IdTipoPlaca;
            vehiculo.Modelo = dto.Modelo;
            vehiculo.Color = dto.Color;
            vehiculo.Anio = dto.Anio;
            vehiculo.Placas = dto.Placas;
            vehiculo.Caracteristicas = dto.Caracteristicas;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);

            if (vehiculo == null)
                return false;

            vehiculo.Activo = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
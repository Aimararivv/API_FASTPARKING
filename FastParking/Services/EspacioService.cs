using FastParking.Data;
using FastParking.DTOs.Espacio;
using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class EspacioService : IEspacioService
    {
        private readonly FastParkingContext _context;

        public EspacioService(FastParkingContext context)
        {
            _context = context;
        }

        public async Task<List<EspacioDTO>> ObtenerTodos()
        {
            return await _context.Espacios
                .Include(e => e.Lote)
                .Select(e => new EspacioDTO
                {
                    IdEspacio = e.IdEspacio,
                    IdLote = e.IdLote,
                    Lote = e.Lote!.Nombre,
                    Numero = e.Numero,
                    Estado = e.Estado
                })
                .ToListAsync();
        }

        public async Task<EspacioDTO?> ObtenerPorId(int id)
        {
            return await _context.Espacios
                .Include(e => e.Lote)
                .Where(e => e.IdEspacio == id)
                .Select(e => new EspacioDTO
                {
                    IdEspacio = e.IdEspacio,
                    IdLote = e.IdLote,
                    Lote = e.Lote!.Nombre,
                    Numero = e.Numero,
                    Estado = e.Estado
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<EspacioDTO>> ObtenerDisponibles()
        {
            return await _context.Espacios
                .Include(e => e.Lote)
                .Where(e => e.Estado == "Disponible")
                .Select(e => new EspacioDTO
                {
                    IdEspacio = e.IdEspacio,
                    IdLote = e.IdLote,
                    Lote = e.Lote!.Nombre,
                    Numero = e.Numero,
                    Estado = e.Estado
                })
                .ToListAsync();
        }

        public async Task<List<EspacioDTO>> ObtenerPorLote(int idLote)
        {
            return await _context.Espacios
                .Include(e => e.Lote)
                .Where(e => e.IdLote == idLote)
                .Select(e => new EspacioDTO
                {
                    IdEspacio = e.IdEspacio,
                    IdLote = e.IdLote,
                    Lote = e.Lote!.Nombre,
                    Numero = e.Numero,
                    Estado = e.Estado
                })
                .ToListAsync();
        }

        public async Task<EspacioDTO?> Crear(CrearEspacioDTO dto)
        {
            bool existe = await _context.Espacios.AnyAsync(e =>
                e.IdLote == dto.IdLote &&
                e.Numero == dto.Numero);

            if (existe)
                return null;

            Espacio espacio = new()
            {
                IdLote = dto.IdLote,
                Numero = dto.Numero,
                Estado = "Disponible"
            };

            _context.Espacios.Add(espacio);

            await _context.SaveChangesAsync();

            return await ObtenerPorId(espacio.IdEspacio);
        }

        public async Task<bool> EditarEstado(int id, string estado)
        {
            var espacio = await _context.Espacios.FindAsync(id);

            if (espacio == null)
                return false;

            espacio.Estado = estado;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
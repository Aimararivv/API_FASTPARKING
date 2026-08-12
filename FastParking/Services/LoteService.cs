using FastParking.Data;
using FastParking.DTOs.Lote;
using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class LoteService : ILoteService
    {
        private readonly FastParkingContext _context;

        public LoteService(FastParkingContext context)
        {
            _context = context;
        }

        public async Task<List<LoteDTO>> ObtenerTodos()
        {
            return await _context.Lotes
                .Select(l => new LoteDTO
                {
                    IdLote = l.IdLote,
                    Nombre = l.Nombre,
                    Ubicacion = l.Ubicacion,
                    Descripcion = l.Descripcion,
                    Capacidad = l.Capacidad,
                    Activo = l.Activo
                })
                .ToListAsync();
        }

        public async Task<LoteDTO?> ObtenerPorId(int id)
        {
            return await _context.Lotes
                .Where(l => l.IdLote == id)
                .Select(l => new LoteDTO
                {
                    IdLote = l.IdLote,
                    Nombre = l.Nombre,
                    Ubicacion = l.Ubicacion,
                    Descripcion = l.Descripcion,
                    Capacidad = l.Capacidad,
                    Activo = l.Activo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<LoteDTO> Crear(CrearLoteDTO dto)
        {
            Lote lote = new()
            {
                Nombre = dto.Nombre,
                Ubicacion = dto.Ubicacion,
                Descripcion = dto.Descripcion,
                Capacidad = dto.Capacidad,
                Activo = true,
                FechaRegistro = DateTime.Now
            };

            _context.Lotes.Add(lote);

            await _context.SaveChangesAsync();

            return await ObtenerPorId(lote.IdLote) ?? new LoteDTO();
        }

        public async Task<bool> Editar(int id, CrearLoteDTO dto)
        {
            var lote = await _context.Lotes.FindAsync(id);

            if (lote == null)
                return false;

            lote.Nombre = dto.Nombre;
            lote.Ubicacion = dto.Ubicacion;
            lote.Descripcion = dto.Descripcion;
            lote.Capacidad = dto.Capacidad;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var lote = await _context.Lotes.FindAsync(id);

            if (lote == null)
                return false;

            lote.Activo = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
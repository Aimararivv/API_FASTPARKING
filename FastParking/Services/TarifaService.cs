using FastParking.Data;
using FastParking.DTOs.Tarifa;
using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class TarifaService : ITarifaService
    {
        private readonly FastParkingContext _context;

        public TarifaService(FastParkingContext context)
        {
            _context = context;
        }

     

        public async Task<List<TarifaDTO>> ObtenerTodas()
        {
            return await _context.Tarifas
                .Include(t => t.Lote)
                .Select(t => new TarifaDTO
                {
                    IdTarifa = t.IdTarifa,
                    IdLote = t.IdLote,
                    Lote = t.Lote!.Nombre,
                    PrecioHora = t.PrecioHora,
                    FechaInicio = t.FechaInicio,
                    FechaFin = t.FechaFin,
                    Activo = t.Activo
                })
                .ToListAsync();
        }

        

        public async Task<TarifaDTO?> ObtenerPorId(int id)
        {
            return await _context.Tarifas
                .Include(t => t.Lote)
                .Where(t => t.IdTarifa == id)
                .Select(t => new TarifaDTO
                {
                    IdTarifa = t.IdTarifa,
                    IdLote = t.IdLote,
                    Lote = t.Lote!.Nombre,
                    PrecioHora = t.PrecioHora,
                    FechaInicio = t.FechaInicio,
                    FechaFin = t.FechaFin,
                    Activo = t.Activo
                })
                .FirstOrDefaultAsync();
        }

        

        public async Task<TarifaDTO> Crear(CrearTarifaDTO dto)
        {
            Tarifa tarifa = new Tarifa
            {
                IdLote = dto.IdLote,
                PrecioHora = dto.PrecioHora,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                Activo = true
            };

            _context.Tarifas.Add(tarifa);

            await _context.SaveChangesAsync();

            var lote = await _context.Lotes.FindAsync(dto.IdLote);

            return new TarifaDTO
            {
                IdTarifa = tarifa.IdTarifa,
                IdLote = tarifa.IdLote,
                Lote = lote!.Nombre,
                PrecioHora = tarifa.PrecioHora,
                FechaInicio = tarifa.FechaInicio,
                FechaFin = tarifa.FechaFin,
                Activo = tarifa.Activo
            };
        }

       

        public async Task<bool> Editar(int id, CrearTarifaDTO dto)
        {
            var tarifa = await _context.Tarifas.FindAsync(id);

            if (tarifa == null)
                return false;

            tarifa.IdLote = dto.IdLote;
            tarifa.PrecioHora = dto.PrecioHora;
            tarifa.FechaInicio = dto.FechaInicio;
            tarifa.FechaFin = dto.FechaFin;

            await _context.SaveChangesAsync();

            return true;
        }

        // ELIMINAR (DESACTIVAR)

        public async Task<bool> Eliminar(int id)
        {
            var tarifa = await _context.Tarifas.FindAsync(id);

            if (tarifa == null)
                return false;

            tarifa.Activo = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
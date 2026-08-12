using FastParking.Interfaces;
using FastParking.Data;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class TipoPlacaService : ITipoPlacaService
    {
        private readonly FastParkingContext _context;

        public TipoPlacaService(FastParkingContext context)
        {
            _context = context;
        }

        

        public async Task<IEnumerable<TipoPlaca>> ObtenerTodas()
        {
            return await _context.TiposPlaca
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        

        public async Task<TipoPlaca?> ObtenerPorId(int id)
        {
            return await _context.TiposPlaca
                .FirstOrDefaultAsync(t => t.IdTipoPlaca == id);
        }

        

        public async Task<TipoPlaca?> Crear(TipoPlaca tipoPlaca)
        {
            var existe = await _context.TiposPlaca
                .AnyAsync(t =>
                    t.Nombre.ToLower() == tipoPlaca.Nombre.ToLower());

            if (existe)
                return null;

            _context.TiposPlaca.Add(tipoPlaca);

            await _context.SaveChangesAsync();

            return tipoPlaca;
        }

        

        public async Task<bool> Editar(
            int id,
            TipoPlaca tipoPlaca)
        {
            var existente = await _context.TiposPlaca
                .FirstOrDefaultAsync(
                    t => t.IdTipoPlaca == id);

            if (existente == null)
                return false;

            existente.Nombre = tipoPlaca.Nombre;

            await _context.SaveChangesAsync();

            return true;
        }

        

        public async Task<bool> Eliminar(int id)
        {
            var tipoPlaca = await _context.TiposPlaca
                .FirstOrDefaultAsync(
                    t => t.IdTipoPlaca == id);

            if (tipoPlaca == null)
                return false;

            _context.TiposPlaca.Remove(tipoPlaca);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
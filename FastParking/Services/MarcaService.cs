using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;
using FastParking.Data;

namespace FastParking.Services
{
    public class MarcaService : IMarcaService
    {
        private readonly FastParkingContext _context;

        public MarcaService(FastParkingContext context)
        {
            _context = context;
        }

        
        public async Task<IEnumerable<Marca>> ObtenerTodas()
        {
            return await _context.Marcas
                .OrderBy(m => m.Nombre)
                .ToListAsync();
        }

        

        public async Task<Marca?> ObtenerPorId(int id)
        {
            return await _context.Marcas
                .FirstOrDefaultAsync(m => m.IdMarca == id);
        }

        

        public async Task<Marca?> Crear(Marca marca)
        {
            var existe = await _context.Marcas
                .AnyAsync(m => m.Nombre.ToLower() == marca.Nombre.ToLower());

            if (existe)
                return null;

            _context.Marcas.Add(marca);

            await _context.SaveChangesAsync();

            return marca;
        }

        

        public async Task<bool> Editar(int id, Marca marca)
        {
            var existente = await _context.Marcas
                .FirstOrDefaultAsync(m => m.IdMarca == id);

            if (existente == null)
                return false;

            existente.Nombre = marca.Nombre;

            await _context.SaveChangesAsync();

            return true;
        }

        

        public async Task<bool> Eliminar(int id)
        {
            var marca = await _context.Marcas
                .FirstOrDefaultAsync(m => m.IdMarca == id);

            if (marca == null)
                return false;

            _context.Marcas.Remove(marca);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
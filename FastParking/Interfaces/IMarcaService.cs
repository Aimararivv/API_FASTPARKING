using FastParking.Models;

namespace FastParking.Interfaces
{
    public interface IMarcaService
    {
        Task<IEnumerable<Marca>> ObtenerTodas();

        Task<Marca?> ObtenerPorId(int id);

        Task<Marca?> Crear(Marca marca);

        Task<bool> Editar(int id, Marca marca);

        Task<bool> Eliminar(int id);
    }
}
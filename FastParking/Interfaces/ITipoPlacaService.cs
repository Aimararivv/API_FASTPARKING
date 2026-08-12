using FastParking.Models;

namespace FastParking.Interfaces
{
    public interface ITipoPlacaService
    {
        Task<IEnumerable<TipoPlaca>> ObtenerTodas();

        Task<TipoPlaca?> ObtenerPorId(int id);

        Task<TipoPlaca?> Crear(TipoPlaca tipoPlaca);

        Task<bool> Editar(int id, TipoPlaca tipoPlaca);

        Task<bool> Eliminar(int id);
    }
}
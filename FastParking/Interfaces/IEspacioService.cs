using FastParking.DTOs.Espacio;

namespace FastParking.Interfaces
{
    public interface IEspacioService
    {
        Task<List<EspacioDTO>> ObtenerTodos();

        Task<EspacioDTO?> ObtenerPorId(int id);

        Task<List<EspacioDTO>> ObtenerDisponibles();

        Task<List<EspacioDTO>> ObtenerPorLote(int idLote);

        Task<EspacioDTO?> Crear(CrearEspacioDTO dto);

        Task<bool> EditarEstado(int id, string estado);
    }
}
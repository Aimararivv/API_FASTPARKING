using FastParking.DTOs.Lote;

namespace FastParking.Interfaces
{
    public interface ILoteService
    {
        Task<List<LoteDTO>> ObtenerTodos();

        Task<LoteDTO?> ObtenerPorId(int id);

        Task<LoteDTO> Crear(CrearLoteDTO dto);

        Task<bool> Editar(int id, CrearLoteDTO dto);

        Task<bool> Eliminar(int id);
    }
}
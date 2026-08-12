using FastParking.DTOs.Tarifa;

namespace FastParking.Interfaces
{
    public interface ITarifaService
    {
        Task<List<TarifaDTO>> ObtenerTodas();

        Task<TarifaDTO?> ObtenerPorId(int id);

        Task<TarifaDTO> Crear(CrearTarifaDTO dto);

        Task<bool> Editar(int id, CrearTarifaDTO dto);

        Task<bool> Eliminar(int id);
    }
}
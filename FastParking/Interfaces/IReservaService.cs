using FastParking.DTOs.Reserva;

namespace FastParking.Interfaces
{
    public interface IReservaService
    {
        Task<List<ReservaDTO>> ObtenerTodas();

        Task<ReservaDTO?> ObtenerPorId(int id);

        Task<List<ReservaDTO>> ObtenerPorUsuario(int idUsuario);

        Task<ReservaDTO?> Crear(CrearReservaDTO dto);

        Task<ReservaDTO?> Actualizar(int id, ActualizarReservaDTO dto);

        Task<bool> Finalizar(int id);

        Task<bool> Cancelar(int id);
    }
}
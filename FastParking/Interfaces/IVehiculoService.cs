using FastParking.DTOs.Vehiculo;

namespace FastParking.Interfaces
{
    public interface IVehiculoService
    {
        Task<List<VehiculoDTO>> ObtenerTodos();

        Task<VehiculoDTO?> ObtenerPorId(int id);

        Task<List<VehiculoDTO>> ObtenerPorUsuario(int idUsuario);

        Task<VehiculoDTO?> Crear(CrearVehiculoDTO dto);

        Task<bool> Editar(int id, CrearVehiculoDTO dto);

        Task<bool> Eliminar(int id);
    }
}
using FastParking.DTOs.Usuario;

namespace FastParking.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<UsuarioDTO>> ObtenerTodos();

        Task<UsuarioDTO?> ObtenerPorId(int id);

        Task<UsuarioDTO?> Crear(CrearUsuarioDTO dto);

        Task<bool> Editar(int id, CrearUsuarioDTO dto);

        Task<bool> Eliminar(int id);

        // Reactiva un usuario dado de baja (Activo = true)
        Task<bool> Activar(int id);
    }
}
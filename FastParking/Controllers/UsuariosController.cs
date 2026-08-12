using FastParking.DTOs.Usuario;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastParking.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

     

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var usuarios = await _usuarioService.ObtenerTodos();

            return Ok(usuarios);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var usuario = await _usuarioService.ObtenerPorId(id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        // CREAR (alta)

        [HttpPost]
        public async Task<IActionResult> Crear(CrearUsuarioDTO dto)
        {
            var usuario = await _usuarioService.Crear(dto);

            if (usuario == null)
                return BadRequest("El correo ya existe.");

            return Ok(usuario);
        }

        // EDITAR (incluye cambio de rol)

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, CrearUsuarioDTO dto)
        {
            bool actualizado = await _usuarioService.Editar(id, dto);

            if (!actualizado)
                return BadRequest("No fue posible actualizar el usuario.");

            return Ok(new
            {
                mensaje = "Usuario actualizado correctamente."
            });
        }

        // DESACTIVAR (baja)

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado = await _usuarioService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Usuario desactivado correctamente."
            });
        }

        
        // REACTIVAR (dar de alta de nuevo)
        
        [HttpPut("{id}/Activar")]
        public async Task<IActionResult> Activar(int id)
        {
            bool activado = await _usuarioService.Activar(id);

            if (!activado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Usuario activado correctamente."
            });
        }
    }
}
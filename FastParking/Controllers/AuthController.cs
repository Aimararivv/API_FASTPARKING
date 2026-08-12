using FastParking.DTOs.Auth;
using FastParking.DTOs.Usuario;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FastParking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUsuarioService _usuarioService;

        // ID de rol fijo para "Cliente" según los datos
        // (Administrador=1, Operador=2, Cliente=3).
        private const int ID_ROL_CLIENTE = 3;

        public AuthController(
            IAuthService authService,
            IUsuarioService usuarioService)
        {
            _authService = authService;
            _usuarioService = usuarioService;
        }

        // LOGIN
       
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var respuesta = await _authService.Login(loginDTO);

            if (respuesta == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos."
                });
            }

            return Ok(respuesta);
        }

        // REGISTRO PÚBLICO (solo Cliente)
  
        [HttpPost("Registro")]
        public async Task<IActionResult> Registro(RegistroClienteDTO dto)
        {
            var crearUsuarioDto = new CrearUsuarioDTO
            {
                IdRol = ID_ROL_CLIENTE,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono ?? string.Empty,
                Correo = dto.Correo,
                Contrasena = dto.Contrasena
            };

            var usuarioCreado = await _usuarioService.Crear(crearUsuarioDto);

            if (usuarioCreado == null)
            {
                return BadRequest(new
                {
                    mensaje = "Ese correo ya está registrado."
                });
            }

            return Ok(usuarioCreado);
        }
    }
}
using FastParking.DTOs.Reserva;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastParking.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaService _service;

        public ReservasController(IReservaService service)
        {
            _service = service;
        }



        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var reservas = await _service.ObtenerTodas();

            return Ok(reservas);
        }

        

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var reserva = await _service.ObtenerPorId(id);

            if (reserva == null)
            {
                return NotFound(new
                {
                    mensaje = "La reserva no existe."
                });
            }

            return Ok(reserva);
        }

        

        [HttpGet("Usuario/{idUsuario}")]
        public async Task<IActionResult> ObtenerPorUsuario(int idUsuario)
        {
            var reservas = await _service.ObtenerPorUsuario(idUsuario);

            return Ok(reservas);
        }

        

        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] CrearReservaDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reserva = await _service.Crear(dto);

            if (reserva == null)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible crear la reserva."
                });
            }

            return Ok(reserva);
        }

       

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ActualizarReservaDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reserva = await _service.Actualizar(id, dto);

            if (reserva == null)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible actualizar la reserva."
                });
            }

            return Ok(reserva);
        }



        [HttpPut("{id}/Finalizar")]
        public async Task<IActionResult> Finalizar(int id)
        {
            var resultado = await _service.Finalizar(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    mensaje = "La reserva no existe."
                });
            }

            return Ok(new
            {
                mensaje = "Reserva finalizada correctamente."
            });
        }

       

        [HttpPut("{id}/Cancelar")]
        public async Task<IActionResult> Cancelar(int id)
        {
            var resultado = await _service.Cancelar(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    mensaje = "La reserva no existe."
                });
            }

            return Ok(new
            {
                mensaje = "Reserva cancelada correctamente."
            });
        }
    }
}
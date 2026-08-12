using FastParking.DTOs.Vehiculo;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FastParking.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculosController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculosController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

       

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var vehiculos = await _vehiculoService.ObtenerTodos();

            return Ok(vehiculos);
        }

        

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var vehiculo = await _vehiculoService.ObtenerPorId(id);

            if (vehiculo == null)
                return NotFound();

            return Ok(vehiculo);
        }

        

        [HttpGet("Usuario/{idUsuario}")]
        public async Task<IActionResult> ObtenerPorUsuario(int idUsuario)
        {
            var vehiculos = await _vehiculoService.ObtenerPorUsuario(idUsuario);

            return Ok(vehiculos);
        }

        

        [HttpPost]
        public async Task<IActionResult> Crear(CrearVehiculoDTO dto)
        {
            var vehiculo = await _vehiculoService.Crear(dto);

            if (vehiculo == null)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible registrar el vehículo."
                });
            }

            return Ok(vehiculo);
        }

        

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(
            int id,
            CrearVehiculoDTO dto)
        {
            bool actualizado =
                await _vehiculoService.Editar(id, dto);

            if (!actualizado)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible actualizar el vehículo."
                });
            }

            return Ok(new
            {
                mensaje = "Vehículo actualizado correctamente."
            });
        }

        

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado =
                await _vehiculoService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Vehículo desactivado correctamente."
            });
        }
    }
}
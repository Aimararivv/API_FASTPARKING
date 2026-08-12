using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastParking.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TipoPlacasController : ControllerBase
    {
        private readonly ITipoPlacaService _tipoPlacaService;

        public TipoPlacasController(
            ITipoPlacaService tipoPlacaService)
        {
            _tipoPlacaService = tipoPlacaService;
        }

       

        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var tipos = await _tipoPlacaService.ObtenerTodas();

            return Ok(tipos);
        }

        

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var tipo = await _tipoPlacaService.ObtenerPorId(id);

            if (tipo == null)
                return NotFound();

            return Ok(tipo);
        }

      

        [HttpPost]
        public async Task<IActionResult> Crear(
            TipoPlaca tipoPlaca)
        {
            var nuevoTipo =
                await _tipoPlacaService.Crear(tipoPlaca);

            if (nuevoTipo == null)
            {
                return BadRequest(new
                {
                    mensaje = "El tipo de placa ya existe."
                });
            }

            return Ok(nuevoTipo);
        }

      

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(
            int id,
            TipoPlaca tipoPlaca)
        {
            var actualizado =
                await _tipoPlacaService.Editar(
                    id,
                    tipoPlaca);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "El tipo de placa no existe."
                });
            }

            return Ok(new
            {
                mensaje = "Tipo de placa actualizado correctamente."
            });
        }

       

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado =
                await _tipoPlacaService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Tipo de placa eliminado correctamente."
            });
        }
    }
}
using FastParking.DTOs.Tarifa;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastParking.Controllers
{
    
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TarifasController : ControllerBase
    {
        private readonly ITarifaService _tarifaService;

        public TarifasController(ITarifaService tarifaService)
        {
            _tarifaService = tarifaService;
        }

       

        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var tarifas = await _tarifaService.ObtenerTodas();

            return Ok(tarifas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var tarifa = await _tarifaService.ObtenerPorId(id);

            if (tarifa == null)
                return NotFound();

            return Ok(tarifa);
        }

      

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        public async Task<IActionResult> Crear(CrearTarifaDTO dto)
        {
            var tarifa = await _tarifaService.Crear(dto);

            return Ok(tarifa);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, CrearTarifaDTO dto)
        {
            bool actualizado = await _tarifaService.Editar(id, dto);

            if (!actualizado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Tarifa actualizada correctamente."
            });
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado = await _tarifaService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Tarifa desactivada correctamente."
            });
        }
    }
}
using FastParking.DTOs.Lote;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FastParking.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ApiController]
    [Route("api/[controller]")]
    public class LotesController : ControllerBase
    {
        private readonly ILoteService _loteService;

        public LotesController(ILoteService loteService)
        {
            _loteService = loteService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            return Ok(await _loteService.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var lote = await _loteService.ObtenerPorId(id);

            if (lote == null)
                return NotFound();

            return Ok(lote);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CrearLoteDTO dto)
        {
            var lote = await _loteService.Crear(dto);

            return Ok(lote);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, CrearLoteDTO dto)
        {
            bool actualizado = await _loteService.Editar(id, dto);

            if (!actualizado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Lote actualizado correctamente."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado = await _loteService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Lote desactivado correctamente."
            });
        }
    }
}
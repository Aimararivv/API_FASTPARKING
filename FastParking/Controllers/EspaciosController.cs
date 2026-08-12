using FastParking.DTOs.Espacio;
using FastParking.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FastParking.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EspaciosController : ControllerBase
    {
        private readonly IEspacioService _espacioService;

        public EspaciosController(IEspacioService espacioService)
        {
            _espacioService = espacioService;
        }

 

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            return Ok(await _espacioService.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var espacio = await _espacioService.ObtenerPorId(id);

            if (espacio == null)
                return NotFound();

            return Ok(espacio);
        }

        [HttpGet("Disponibles")]
        public async Task<IActionResult> ObtenerDisponibles()
        {
            return Ok(await _espacioService.ObtenerDisponibles());
        }

        [HttpGet("Lote/{idLote}")]
        public async Task<IActionResult> ObtenerPorLote(int idLote)
        {
            return Ok(await _espacioService.ObtenerPorLote(idLote));
        }

 

        [Authorize(Roles = "Administrador,Operador")]
        [HttpPost]
        public async Task<IActionResult> Crear(CrearEspacioDTO dto)
        {
            var espacio = await _espacioService.Crear(dto);

            if (espacio == null)
                return BadRequest("El espacio ya existe.");

            return Ok(espacio);
        }

        [Authorize(Roles = "Administrador,Operador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> EditarEstado(
            int id,
            [FromQuery] string estado)
        {
            bool actualizado =
                await _espacioService.EditarEstado(id, estado);

            if (!actualizado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Estado actualizado correctamente."
            });
        }
    }
}
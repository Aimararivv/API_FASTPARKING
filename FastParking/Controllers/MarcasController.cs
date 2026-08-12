using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastParking.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MarcasController : ControllerBase
    {
        private readonly IMarcaService _marcaService;

        public MarcasController(IMarcaService marcaService)
        {
            _marcaService = marcaService;
        }

      

        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var marcas = await _marcaService.ObtenerTodas();

            return Ok(marcas);
        }

   

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var marca = await _marcaService.ObtenerPorId(id);

            if (marca == null)
                return NotFound();

            return Ok(marca);
        }

        

        [HttpPost]
        public async Task<IActionResult> Crear(Marca marca)
        {
            var nuevaMarca = await _marcaService.Crear(marca);

            if (nuevaMarca == null)
            {
                return BadRequest(new
                {
                    mensaje = "La marca ya existe."
                });
            }

            return Ok(nuevaMarca);
        }

       

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(
            int id,
            Marca marca)
        {
            var actualizado = await _marcaService.Editar(id, marca);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "La marca no existe."
                });
            }

            return Ok(new
            {
                mensaje = "Marca actualizada correctamente."
            });
        }

        

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _marcaService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Marca eliminada correctamente."
            });
        }
    }
}
using FastParking.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FastParking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly FastParkingContext _context;

        public RolesController(FastParkingContext context)
        {
            _context = context;
        }

        // GET: api/Roles
        [HttpGet]
        public async Task<IActionResult> ObtenerRoles()
        {
            var roles = await _context.Roles.ToListAsync();

            return Ok(roles);
        }
    }
}
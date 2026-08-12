using FastParking.Data;
using FastParking.DTOs.Reserva;
using FastParking.Interfaces;
using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Services
{
    public class ReservaService : IReservaService
    {
        private readonly FastParkingContext _context;

        public ReservaService(FastParkingContext context)
        {
            _context = context;
        }

        

        public async Task<List<ReservaDTO>> ObtenerTodas()
        {
            var reservas = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Vehiculo)
                .Include(r => r.Espacio)
                    .ThenInclude(e => e.Lote)
                .Include(r => r.Tarifa)
                    .ThenInclude(t => t.Lote)
                .ToListAsync();

            return reservas
                .Select(MapearReserva)
                .ToList();
        }

     

        public async Task<ReservaDTO?> ObtenerPorId(int id)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Vehiculo)
                .Include(r => r.Espacio)
                    .ThenInclude(e => e.Lote)
                .Include(r => r.Tarifa)
                    .ThenInclude(t => t.Lote)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
                return null;

            return MapearReserva(reserva);
        }


        public async Task<List<ReservaDTO>> ObtenerPorUsuario(int idUsuario)
        {
            var reservas = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Vehiculo)
                .Include(r => r.Espacio)
                    .ThenInclude(e => e.Lote)
                .Include(r => r.Tarifa)
                    .ThenInclude(t => t.Lote)
                .Where(r => r.IdUsuario == idUsuario)
                .ToListAsync();

            return reservas
                .Select(MapearReserva)
                .ToList();
        }

        // CREAR RESERVA

        public async Task<ReservaDTO?> Crear(CrearReservaDTO dto)
        {
            // Validar usuario

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == dto.IdUsuario &&
                    u.Activo);

            if (usuario == null)
                return null;

            // Validar vehículo

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v =>
                    v.IdVehiculo == dto.IdVehiculo &&
                    v.IdUsuario == dto.IdUsuario &&
                    v.Activo);

            if (vehiculo == null)
                return null;

            // Validar tarifa

            var tarifa = await _context.Tarifas
                .Include(t => t.Lote)
                .FirstOrDefaultAsync(t =>
                    t.IdTarifa == dto.IdTarifa &&
                    t.Activo);

            if (tarifa == null)
                return null;

            // Validar espacio

            var espacio = await _context.Espacios
                .Include(e => e.Lote)
                .FirstOrDefaultAsync(e =>
                    e.IdEspacio == dto.IdEspacio);

            if (espacio == null)
                return null;

            // El espacio debe estar disponible

            if (!espacio.Estado.Equals(
                    "Disponible",
                    StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Validar que tarifa y espacio pertenezcan al mismo lote

            if (espacio.IdLote != tarifa.IdLote)
                return null;

            // Validar horas

            if (dto.HoraFin <= dto.HoraInicio)
                return null;

            // Validar que la reserva no esté en el pasado

            if (dto.HoraInicio < DateTime.Now)
                return null;

            // Verificar si existe otra reserva activa

            bool ocupado = await _context.Reservas
                .AnyAsync(r =>
                    r.IdEspacio == dto.IdEspacio &&
                    r.Estado == "Activa" &&
                    (
                        dto.HoraInicio < r.HoraFin &&
                        dto.HoraFin > r.HoraInicio
                    ));

            if (ocupado)
                return null;

            // Calcular monto

            decimal horas =
                (decimal)(dto.HoraFin - dto.HoraInicio).TotalHours;

            decimal monto =
                Math.Round(
                    horas * tarifa.PrecioHora,
                    2
                );

            // Crear código único

            string codigoReserva;

            do
            {
                codigoReserva =
                    "FP" +
                    DateTime.Now.ToString("yyyyMMddHHmmssfff");

            } while (await _context.Reservas
                .AnyAsync(r => r.CodigoReserva == codigoReserva));

            // Crear reserva

            var reserva = new Reserva
            {
                CodigoReserva = codigoReserva,

                IdUsuario = dto.IdUsuario,

                IdVehiculo = dto.IdVehiculo,

                IdEspacio = dto.IdEspacio,

                IdTarifa = dto.IdTarifa,

                FechaReserva = DateTime.Now,

                HoraInicio = dto.HoraInicio,

                HoraFin = dto.HoraFin,

                Monto = monto,

                Estado = "Activa"
            };

            _context.Reservas.Add(reserva);

            // Cambiar estado del espacio

            espacio.Estado = "Reservado";

            await _context.SaveChangesAsync();

            // Regresar reserva creada

            return await ObtenerPorId(reserva.IdReserva);
        }

        // ACTUALIZAR RESERVA

        public async Task<ReservaDTO?> Actualizar(
            int id,
            ActualizarReservaDTO dto)
        {
            // Buscar reserva

            var reserva = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Vehiculo)
                .Include(r => r.Espacio)
                    .ThenInclude(e => e.Lote)
                .Include(r => r.Tarifa)
                    .ThenInclude(t => t.Lote)
                .FirstOrDefaultAsync(r =>
                    r.IdReserva == id);

            if (reserva == null)
                return null;

            // Solo se pueden modificar reservas activas

            if (!reserva.Estado.Equals(
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Validar vehículo

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v =>
                    v.IdVehiculo == dto.IdVehiculo &&
                    v.IdUsuario == reserva.IdUsuario &&
                    v.Activo);

            if (vehiculo == null)
                return null;

            // Validar tarifa

            var tarifa = await _context.Tarifas
                .Include(t => t.Lote)
                .FirstOrDefaultAsync(t =>
                    t.IdTarifa == dto.IdTarifa &&
                    t.Activo);

            if (tarifa == null)
                return null;

            // Validar espacio

            if (reserva.Espacio == null)
                return null;

            // La tarifa debe pertenecer al mismo lote del espacio

            if (reserva.Espacio.IdLote != tarifa.IdLote)
                return null;

            // Validar horas

            if (dto.HoraFin <= dto.HoraInicio)
                return null;

            // Verificar que la fecha no sea pasada

            if (dto.HoraInicio < DateTime.Now)
                return null;

            // Verificar conflicto con otra reserva
            // Excluimos la reserva que estamos actualizando.

            bool ocupado = await _context.Reservas
                .AnyAsync(r =>
                    r.IdReserva != id &&
                    r.IdEspacio == reserva.IdEspacio &&
                    r.Estado == "Activa" &&
                    dto.HoraInicio < r.HoraFin &&
                    dto.HoraFin > r.HoraInicio);

            if (ocupado)
                return null;

            // Calcular nuevo monto

            decimal horas =
                (decimal)(dto.HoraFin - dto.HoraInicio).TotalHours;

            decimal monto =
                Math.Round(
                    horas * tarifa.PrecioHora,
                    2
                );

            // Actualizar datos

            reserva.IdVehiculo = dto.IdVehiculo;

            reserva.IdTarifa = dto.IdTarifa;

            reserva.HoraInicio = dto.HoraInicio;

            reserva.HoraFin = dto.HoraFin;

            reserva.Monto = monto;

            // Guardar

            await _context.SaveChangesAsync();

            // Regresar reserva actualizada

            return await ObtenerPorId(reserva.IdReserva);
        }

        // FINALIZAR RESERVA

        public async Task<bool> Finalizar(int id)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Espacio)
                .FirstOrDefaultAsync(r =>
                    r.IdReserva == id);

            if (reserva == null)
                return false;

            // Ya no se puede finalizar una reserva que
            // ya fue cancelada o finalizada.
            if (!reserva.Estado.Equals(
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            reserva.Estado = "Finalizada";

            // Liberar espacio
            if (reserva.Espacio != null)
            {
                reserva.Espacio.Estado = "Disponible";
            }

            await _context.SaveChangesAsync();

            return true;
        }

        // CANCELAR RESERVA

        public async Task<bool> Cancelar(int id)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Espacio)
                .FirstOrDefaultAsync(r =>
                    r.IdReserva == id);

            if (reserva == null)
                return false;

            // Solo se puede cancelar una reserva activa
            if (!reserva.Estado.Equals(
                    "Activa",
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            reserva.Estado = "Cancelada";

            // Liberar espacio
            if (reserva.Espacio != null)
            {
                reserva.Espacio.Estado = "Disponible";
            }

            await _context.SaveChangesAsync();

            return true;
        }

        // MAPEAR RESERVA -> DTO

        private ReservaDTO MapearReserva(Reserva reserva)
        {
            string cliente = "";

            if (reserva.Usuario != null)
            {
                cliente =
                    $"{reserva.Usuario.Nombre} {reserva.Usuario.Apellido}"
                    .Trim();
            }

            string vehiculo = "";

            if (reserva.Vehiculo != null)
            {
                vehiculo = reserva.Vehiculo.Placas;
            }

            string lote = "";

            if (reserva.Espacio?.Lote != null)
            {
                lote = reserva.Espacio.Lote.Nombre;
            }
            else if (reserva.Tarifa?.Lote != null)
            {
                lote = reserva.Tarifa.Lote.Nombre;
            }

            string tarifaDescripcion = "";

            if (reserva.Tarifa != null)
            {
                tarifaDescripcion =
                    $"{lote} - ${reserva.Tarifa.PrecioHora:F2}/hora";
            }

            return new ReservaDTO
            {
                IdReserva = reserva.IdReserva,

                CodigoReserva = reserva.CodigoReserva,

                IdUsuario = reserva.IdUsuario,

                Cliente = cliente,

                IdVehiculo = reserva.IdVehiculo,

                Vehiculo = vehiculo,

                IdEspacio = reserva.IdEspacio,

                NumeroEspacio = reserva.Espacio?.Numero ?? 0,

                Lote = lote,

                IdTarifa = reserva.IdTarifa,

                Tarifa = tarifaDescripcion,

                PrecioHora = reserva.Tarifa?.PrecioHora ?? 0,

                FechaReserva = reserva.FechaReserva,

                HoraInicio = reserva.HoraInicio,

                HoraFin = reserva.HoraFin,

                Monto = reserva.Monto,

                Estado = reserva.Estado
            };
        }
    }
}
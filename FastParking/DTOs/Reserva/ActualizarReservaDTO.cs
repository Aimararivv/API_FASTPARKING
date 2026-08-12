namespace FastParking.DTOs.Reserva
{
    public class ActualizarReservaDTO
    {
        public int IdVehiculo { get; set; }

        public int IdTarifa { get; set; }

        public DateTime HoraInicio { get; set; }

        public DateTime HoraFin { get; set; }
    }
}
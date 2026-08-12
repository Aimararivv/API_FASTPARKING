namespace FastParking.DTOs.Reserva
{
    public class CrearReservaDTO
    {
        public int IdUsuario { get; set; }

        public int IdVehiculo { get; set; }

        public int IdEspacio { get; set; }

        public int IdTarifa { get; set; }

        public DateTime HoraInicio { get; set; }

        public DateTime HoraFin { get; set; }
    }
}
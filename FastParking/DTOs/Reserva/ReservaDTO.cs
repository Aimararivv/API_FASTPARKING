namespace FastParking.DTOs.Reserva
{
    public class ReservaDTO
    {
        public int IdReserva { get; set; }

        public string CodigoReserva { get; set; } = string.Empty;

        public int IdUsuario { get; set; }

        public string Cliente { get; set; } = string.Empty;

        public int IdVehiculo { get; set; }

        public string Vehiculo { get; set; } = string.Empty;

        public int IdEspacio { get; set; }

        public int NumeroEspacio { get; set; }

        // Nombre del lote
        public string Lote { get; set; } = string.Empty;

        public int IdTarifa { get; set; }

        // Descripción de la tarifa
        public string Tarifa { get; set; } = string.Empty;

        public decimal PrecioHora { get; set; }

        public DateTime FechaReserva { get; set; }

        public DateTime HoraInicio { get; set; }

        public DateTime HoraFin { get; set; }

        public decimal Monto { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}
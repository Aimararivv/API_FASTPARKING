namespace FastParking.DTOs.Tarifa
{
    public class TarifaDTO
    {
        public int IdTarifa { get; set; }

        public int IdLote { get; set; }

        public string Lote { get; set; } = string.Empty;

        public decimal PrecioHora { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public bool Activo { get; set; }
    }
}
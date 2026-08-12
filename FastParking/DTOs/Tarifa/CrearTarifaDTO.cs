using System.ComponentModel.DataAnnotations;

namespace FastParking.DTOs.Tarifa
{
    public class CrearTarifaDTO
    {
        [Required]
        public int IdLote { get; set; }

        [Required]
        public decimal PrecioHora { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }
    }
}
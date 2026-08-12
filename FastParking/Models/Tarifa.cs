using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("Tarifa")]
    public class Tarifa
    {
        [Key]
        public int IdTarifa { get; set; }

        public int IdLote { get; set; }

        public decimal PrecioHora { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public bool Activo { get; set; }

        [ForeignKey(nameof(IdLote))]
        public Lote? Lote { get; set; }

        public ICollection<Reserva>? Reservas { get; set; }
    }
}
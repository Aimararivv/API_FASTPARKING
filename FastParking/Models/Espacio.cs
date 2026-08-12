using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("Espacio")]
    public class Espacio
    {
        [Key]
        public int IdEspacio { get; set; }

        public int IdLote { get; set; }

        public int Numero { get; set; }

        public string Estado { get; set; } = string.Empty;

        [ForeignKey(nameof(IdLote))]
        public Lote? Lote { get; set; }

        public ICollection<Reserva>? Reservas { get; set; }
    }
}
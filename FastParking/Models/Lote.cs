using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("Lote")]
    public class Lote
    {
        [Key]
        public int IdLote { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int Capacidad { get; set; }

        public bool Activo { get; set; }

        public DateTime FechaRegistro { get; set; }

        public ICollection<Espacio>? Espacios { get; set; }

        public ICollection<Tarifa>? Tarifas { get; set; }
    }
}
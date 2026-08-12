using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("TipoPlaca")]
    public class TipoPlaca
    {
        [Key]
        public int IdTipoPlaca { get; set; }

        [Required]
        [StringLength(40)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Vehiculo>? Vehiculos { get; set; }
    }
}
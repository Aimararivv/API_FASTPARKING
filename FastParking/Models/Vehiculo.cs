using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("Vehiculo")]
    public class Vehiculo
    {
        [Key]
        public int IdVehiculo { get; set; }

        public int IdUsuario { get; set; }

        public int IdMarca { get; set; }

        public int IdTipoPlaca { get; set; }

        [Required]
        public string Modelo { get; set; } = string.Empty;

        [Required]
        public string Color { get; set; } = string.Empty;

        public int Anio { get; set; }

        [Required]
        public string Placas { get; set; } = string.Empty;

        public string? Caracteristicas { get; set; }

        public bool Activo { get; set; }

        public DateTime FechaRegistro { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        [ForeignKey(nameof(IdMarca))]
        public Marca? Marca { get; set; }

        [ForeignKey(nameof(IdTipoPlaca))]
        public TipoPlaca? TipoPlaca { get; set; }

        public ICollection<Reserva>? Reservas { get; set; }
    }
}
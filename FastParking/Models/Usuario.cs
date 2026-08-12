using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("Usuario")]
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        public int IdRol { get; set; }

        [Required]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(15)]
        public string? Telefono { get; set; }

        [Required]
        [StringLength(120)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Contrasena { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Relaciones
        [ForeignKey(nameof(IdRol))]
        public Rol? Rol { get; set; }

        public ICollection<Vehiculo>? Vehiculos { get; set; }

        public ICollection<Reserva>? Reservas { get; set; }
    }
}
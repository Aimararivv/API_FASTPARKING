using System.ComponentModel.DataAnnotations;

namespace FastParking.DTOs.Auth
{
    public class RegistroClienteDTO
    {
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
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Contrasena { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastParking.Models
{
    [Table("Reserva")]
    public class Reserva
    {
        [Key]
        public int IdReserva { get; set; }

        public string CodigoReserva { get; set; } = string.Empty;

        public int IdUsuario { get; set; }

        public int IdVehiculo { get; set; }

        public int IdEspacio { get; set; }

        public int IdTarifa { get; set; }

        public DateTime FechaReserva { get; set; }

        public DateTime HoraInicio { get; set; }

        public DateTime HoraFin { get; set; }

        public decimal Monto { get; set; }

        public string Estado { get; set; } = string.Empty;

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        public Vehiculo? Vehiculo { get; set; }

        [ForeignKey(nameof(IdEspacio))]
        public Espacio? Espacio { get; set; }

        [ForeignKey(nameof(IdTarifa))]
        public Tarifa? Tarifa { get; set; }
    }
}
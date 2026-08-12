namespace FastParking.DTOs.Vehiculo
{
    public class VehiculoDTO
    {
        public int IdVehiculo { get; set; }

        public int IdUsuario { get; set; }

        public string Propietario { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public string TipoPlaca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public int Anio { get; set; }

        public string Placas { get; set; } = string.Empty;

        public string? Caracteristicas { get; set; }

        public bool Activo { get; set; }
    }
}
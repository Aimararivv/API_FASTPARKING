namespace FastParking.DTOs.Vehiculo
{
    public class CrearVehiculoDTO
    {
        public int IdUsuario { get; set; }

        public int IdMarca { get; set; }

        public int IdTipoPlaca { get; set; }

        public string Modelo { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public int Anio { get; set; }

        public string Placas { get; set; } = string.Empty;

        public string? Caracteristicas { get; set; }
    }
}
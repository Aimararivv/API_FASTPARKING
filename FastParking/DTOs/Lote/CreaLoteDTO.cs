namespace FastParking.DTOs.Lote
{
    public class CrearLoteDTO
    {
        public string Nombre { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int Capacidad { get; set; }
    }
}
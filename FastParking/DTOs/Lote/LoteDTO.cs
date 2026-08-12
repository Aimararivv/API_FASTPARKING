namespace FastParking.DTOs.Lote
{
    public class LoteDTO
    {
        public int IdLote { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int Capacidad { get; set; }

        public bool Activo { get; set; }
    }
}
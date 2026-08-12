namespace FastParking.DTOs.Espacio
{
    public class EspacioDTO
    {
        public int IdEspacio { get; set; }

        public int IdLote { get; set; }

        public string Lote { get; set; } = string.Empty;

        public int Numero { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}
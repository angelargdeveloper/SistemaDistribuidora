namespace SistemaDistribuidora.Models
{
    public class ProveedorProductoRequest
    {
        public int ProveedorId { get; set; }
        public string? ClaveProveedor { get; set; }
        public decimal Costo { get; set; }
    }
}
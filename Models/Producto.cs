namespace SistemaDistribuidora.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string? Clave { get; set; }
        public string? Nombre { get; set; }
        public int TipoProductoId { get; set; }
        public string? TipoProductoNombre { get; set; }
        public bool EsActivo { get; set; }
        public decimal? Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<ProveedorProducto> Proveedores { get; set; } = new List<ProveedorProducto>();
    }

    public class ProveedorProducto
    {
        public int ProductoProveedorId { get; set; }
        public int ProveedorId { get; set; }
        public string? ProveedorNombre { get; set; }
        public string? ClaveProveedor { get; set; }
        public decimal Costo { get; set; }
    }
}
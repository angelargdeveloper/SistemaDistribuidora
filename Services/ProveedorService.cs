using SistemaDistribuidora.Data;
using SistemaDistribuidora.Models;
using System.Data;
using System.Data.SqlClient;

namespace SistemaDistribuidora.Services
{
    public class ProveedorService
    {
        private readonly ConexionBD _conexionBD;

        public ProveedorService(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public List<Proveedor> ObtenerTodosProveedores()
        {
            var proveedores = new List<Proveedor>();

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_GetAllProveedores", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            proveedores.Add(new Proveedor
                            {
                                ProveedorId = reader.GetInt32("ProveedorId"),
                                Nombre = reader.GetString("Nombre"),
                                Descripcion = reader.IsDBNull("Descripcion") ? null : reader.GetString("Descripcion")
                            });
                        }
                    }
                }
            }

            return proveedores;
        }

        public List<ProveedorProducto> ObtenerProveedoresPorProductoId(int productoId)
        {
            var proveedores = new List<ProveedorProducto>();

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_GetProveedoresByProductoId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoId", productoId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            proveedores.Add(new ProveedorProducto
                            {
                                ProductoProveedorId = reader.GetInt32("ProductoProveedorId"),
                                ProveedorId = reader.GetInt32("ProveedorId"),
                                ProveedorNombre = reader.GetString("ProveedorNombre"),
                                ClaveProveedor = reader.GetString("ClaveProveedor"),
                                Costo = reader.GetDecimal("Costo")
                            });
                        }
                    }
                }
            }

            return proveedores;
        }
    }
}
using SistemaDistribuidora.Data;
using SistemaDistribuidora.Models;
using System.Data;
using System.Data.SqlClient;

namespace SistemaDistribuidora.Services
{
    public class ProductoService
    {
        private readonly ConexionBD _conexionBD;

        public ProductoService(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public List<Producto> ObtenerProductos(FiltroBusqueda filtros)
        {
            var productos = new List<Producto>();

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_GetProductos", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Clave", string.IsNullOrEmpty(filtros.Clave) ? (object)DBNull.Value : filtros.Clave);
                    command.Parameters.AddWithValue("@TipoProductoId", filtros.TipoProductoId.HasValue ? (object)filtros.TipoProductoId.Value : DBNull.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                ProductoId = reader.GetInt32("ProductoId"),
                                Clave = reader.GetString("Clave"),
                                Nombre = reader.GetString("Nombre"),
                                TipoProductoId = reader.GetInt32("TipoProductoId"),
                                TipoProductoNombre = reader.GetString("TipoProductoNombre"),
                                EsActivo = reader.GetBoolean("EsActivo"),
                                Precio = reader.IsDBNull("Precio") ? null : reader.GetDecimal("Precio"),
                                FechaCreacion = reader.GetDateTime("FechaCreacion")
                            });
                        }
                    }
                }
            }

            return productos;
        }

        public Producto ObtenerProductoPorId(int id)
        {
            Producto producto = null;

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_GetProductoById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoId", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            producto = new Producto
                            {
                                ProductoId = reader.GetInt32("ProductoId"),
                                Clave = reader.GetString("Clave"),
                                Nombre = reader.GetString("Nombre"),
                                TipoProductoId = reader.GetInt32("TipoProductoId"),
                                TipoProductoNombre = reader.GetString("TipoProductoNombre"),
                                EsActivo = reader.GetBoolean("EsActivo"),
                                Precio = reader.IsDBNull("Precio") ? null : reader.GetDecimal("Precio"),
                                FechaCreacion = reader.GetDateTime("FechaCreacion")
                            };
                        }
                    }
                }
            }

            return producto;
        }

        public Producto ObtenerProductoConProveedores(int id)
        {
            Producto producto = null;

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_GetProductoWithProveedores", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoId", id);

                    using (var reader = command.ExecuteReader())
                    {
                        // Primera tabla: datos del producto
                        if (reader.Read())
                        {
                            producto = new Producto
                            {
                                ProductoId = reader.GetInt32("ProductoId"),
                                Clave = reader.GetString("Clave"),
                                Nombre = reader.GetString("Nombre"),
                                TipoProductoId = reader.GetInt32("TipoProductoId"),
                                TipoProductoNombre = reader.GetString("TipoProductoNombre"),
                                EsActivo = reader.GetBoolean("EsActivo"),
                                Precio = reader.IsDBNull("Precio") ? null : reader.GetDecimal("Precio"),
                                FechaCreacion = reader.GetDateTime("FechaCreacion")
                            };
                        }

                        // Segunda tabla: proveedores del producto
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                producto.Proveedores.Add(new ProveedorProducto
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
            }

            return producto;
        }

        public int CrearProducto(Producto producto)
        {
            int nuevoId = 0;

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_InsertProducto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Clave", producto.Clave);
                    command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                    command.Parameters.AddWithValue("@TipoProductoId", producto.TipoProductoId);
                    command.Parameters.AddWithValue("@EsActivo", producto.EsActivo);
                    command.Parameters.AddWithValue("@Precio", producto.Precio ?? (object)DBNull.Value);

                    var outputParam = new SqlParameter("@ProductoId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    command.ExecuteNonQuery();
                    nuevoId = (int)outputParam.Value;
                }
            }

            return nuevoId;
        }

        public void ActualizarProducto(Producto producto)
        {
            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_UpdateProducto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoId", producto.ProductoId);
                    command.Parameters.AddWithValue("@Clave", producto.Clave);
                    command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                    command.Parameters.AddWithValue("@TipoProductoId", producto.TipoProductoId);
                    command.Parameters.AddWithValue("@EsActivo", producto.EsActivo);
                    command.Parameters.AddWithValue("@Precio", producto.Precio ?? (object)DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void EliminarProducto(int id)
        {
            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_DeleteProducto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoId", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void AgregarProveedorAProducto(int productoId, int proveedorId, string claveProveedor, decimal costo)
        {
            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_AddProveedorToProducto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoId", productoId);
                    command.Parameters.AddWithValue("@ProveedorId", proveedorId);
                    command.Parameters.AddWithValue("@ClaveProveedor", claveProveedor);
                    command.Parameters.AddWithValue("@Costo", costo);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void EliminarProveedorDeProducto(int productoProveedorId)
        {
            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_RemoveProveedorFromProducto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductoProveedorId", productoProveedorId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool VerificarClaveExistente(string clave, int? productoId = null)
        {
            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_CheckClaveExists", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Clave", clave);
                    command.Parameters.AddWithValue("@ProductoId", productoId ?? (object)DBNull.Value);

                    var result = (int)command.ExecuteScalar();
                    return result > 0;
                }
            }
        }
    }
}
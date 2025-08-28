using SistemaDistribuidora.Data;
using SistemaDistribuidora.Models;
using System.Data;
using System.Data.SqlClient;

namespace SistemaDistribuidora.Services
{
    public class TipoProductoService
    {
        private readonly ConexionBD _conexionBD;

        public TipoProductoService(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public List<TipoProducto> ObtenerTodosTiposProducto()
        {
            var tipos = new List<TipoProducto>();

            using (var connection = _conexionBD.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("sp_GetAllTiposProducto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tipos.Add(new TipoProducto
                            {
                                TipoProductoId = reader.GetInt32("TipoProductoId"),
                                Nombre = reader.GetString("Nombre"),
                                Descripcion = reader.IsDBNull("Descripcion") ? null : reader.GetString("Descripcion")
                            });
                        }
                    }
                }
            }

            return tipos;
        }
    }
}
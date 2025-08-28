using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaDistribuidora.Models;
using SistemaDistribuidora.Services;
using System.Collections.Generic;

namespace SistemaDistribuidora.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoAPIController : ControllerBase
    {
        private readonly ProductoService _productoService;
        private readonly TipoProductoService _tipoProductoService;
        private readonly ProveedorService _proveedorService;

        public ProductoAPIController(
            ProductoService productoService,
            TipoProductoService tipoProductoService,
            ProveedorService proveedorService)
        {
            _productoService = productoService;
            _tipoProductoService = tipoProductoService;
            _proveedorService = proveedorService;
        }

        // GET: api/ProductoAPI
        [HttpGet]
        public IActionResult GetProductos([FromQuery] string clave = null, [FromQuery] int? tipoProductoId = null)
        {
            try
            {
                var filtros = new FiltroBusqueda { Clave = clave, TipoProductoId = tipoProductoId };
                var productos = _productoService.ObtenerProductos(filtros);
                return Ok(new { success = true, data = productos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al obtener productos: " + ex.Message });
            }
        }

        // GET: api/ProductoAPI/5
        [HttpGet("{id}")]
        public IActionResult GetProducto(int id)
        {
            try
            {
                var producto = _productoService.ObtenerProductoConProveedores(id);
                if (producto == null)
                {
                    return NotFound(new { success = false, message = "Producto no encontrado" });
                }
                return Ok(new { success = true, data = producto });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al obtener el producto: " + ex.Message });
            }
        }

        // POST: api/ProductoAPI
        [HttpPost]
        public IActionResult PostProducto([FromBody] Producto producto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Datos inválidos", errors = ModelState });
                }

                // Verificar si la clave ya existe
                if (_productoService.VerificarClaveExistente(producto.Clave))
                {
                    return BadRequest(new { success = false, message = "La clave ya existe" });
                }

                var productoId = _productoService.CrearProducto(producto);
                return CreatedAtAction(nameof(GetProducto), new { id = productoId },
                    new { success = true, message = "Producto creado exitosamente", id = productoId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al crear el producto: " + ex.Message });
            }
        }

        // PUT: api/ProductoAPI/5
        [HttpPut("{id}")]
        public IActionResult PutProducto(int id, [FromBody] Producto producto)
        {
            try
            {
                if (id != producto.ProductoId)
                {
                    return BadRequest(new { success = false, message = "IDs no coinciden" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Datos inválidos", errors = ModelState });
                }

                // Verificar si la clave ya existe (excluyendo el actual)
                if (_productoService.VerificarClaveExistente(producto.Clave, producto.ProductoId))
                {
                    return BadRequest(new { success = false, message = "La clave ya existe" });
                }

                _productoService.ActualizarProducto(producto);
                return Ok(new { success = true, message = "Producto actualizado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al actualizar el producto: " + ex.Message });
            }
        }

        // DELETE: api/ProductoAPI/5
        [HttpDelete("{id}")]
        public IActionResult DeleteProducto(int id)
        {
            try
            {
                var producto = _productoService.ObtenerProductoPorId(id);
                if (producto == null)
                {
                    return NotFound(new { success = false, message = "Producto no encontrado" });
                }

                _productoService.EliminarProducto(id);
                return Ok(new { success = true, message = "Producto eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al eliminar el producto: " + ex.Message });
            }
        }

        // GET: api/ProductoAPI/5/Proveedores
        [HttpGet("{id}/Proveedores")]
        public IActionResult GetProveedoresProducto(int id)
        {
            try
            {
                var proveedores = _proveedorService.ObtenerProveedoresPorProductoId(id);
                return Ok(new { success = true, data = proveedores });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al obtener proveedores: " + ex.Message });
            }
        }

        // POST: api/ProductoAPI/5/Proveedores
        [HttpPost("{id}/Proveedores")]
        public IActionResult PostProveedorProducto(int id, [FromBody] ProveedorProductoRequest request)
        {
            try
            {
                _productoService.AgregarProveedorAProducto(id, request.ProveedorId, request.ClaveProveedor, request.Costo);
                return Ok(new { success = true, message = "Proveedor agregado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al agregar proveedor: " + ex.Message });
            }
        }

        // DELETE: api/ProductoAPI/Proveedores/5
        [HttpDelete("Proveedores/{proveedorProductoId}")]
        public IActionResult DeleteProveedorProducto(int proveedorProductoId)
        {
            try
            {
                _productoService.EliminarProveedorDeProducto(proveedorProductoId);
                return Ok(new { success = true, message = "Proveedor eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al eliminar proveedor: " + ex.Message });
            }
        }
    }

    public class ProveedorProductoRequest
    {
        public int ProveedorId { get; set; }
        public string ClaveProveedor { get; set; }
        public decimal Costo { get; set; }
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaDistribuidora.Services;

namespace SistemaDistribuidora.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogoAPIController : ControllerBase
    {
        private readonly TipoProductoService _tipoProductoService;
        private readonly ProveedorService _proveedorService;

        public CatalogoAPIController(TipoProductoService tipoProductoService, ProveedorService proveedorService)
        {
            _tipoProductoService = tipoProductoService;
            _proveedorService = proveedorService;
        }

        // GET: api/CatalogoAPI/TiposProducto
        [HttpGet("TiposProducto")]
        public IActionResult GetTiposProducto()
        {
            try
            {
                var tipos = _tipoProductoService.ObtenerTodosTiposProducto();
                return Ok(new { success = true, data = tipos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al obtener tipos de producto: " + ex.Message });
            }
        }

        // GET: api/CatalogoAPI/Proveedores
        [HttpGet("Proveedores")]
        public IActionResult GetProveedores()
        {
            try
            {
                var proveedores = _proveedorService.ObtenerTodosProveedores();
                return Ok(new { success = true, data = proveedores });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al obtener proveedores: " + ex.Message });
            }
        }
    }
}
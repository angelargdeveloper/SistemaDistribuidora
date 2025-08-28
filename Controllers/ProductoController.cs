using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaDistribuidora.Models;
using SistemaDistribuidora.Services;
using System.Diagnostics;

namespace SistemaDistribuidora.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;
        private readonly TipoProductoService _tipoProductoService;
        private readonly ProveedorService _proveedorService;

        public ProductoController(
            ProductoService productoService,
            TipoProductoService tipoProductoService,
            ProveedorService proveedorService)
        {
            _productoService = productoService;
            _tipoProductoService = tipoProductoService;
            _proveedorService = proveedorService;
        }

        // GET: Producto - Listado con filtros
        public IActionResult Index(string clave, int? tipoProductoId)
        {
            var filtros = new FiltroBusqueda { Clave = clave, TipoProductoId = tipoProductoId };
            var productos = _productoService.ObtenerProductos(filtros);

            ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
            ViewBag.Filtros = filtros;

            return View(productos);
        }

        // GET: Producto/Create - Formulario de creación
        public IActionResult Create()
        {
            ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
            return View();
        }

        // POST: Producto/Create - Crear nuevo producto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si la clave ya existe
                    if (_productoService.VerificarClaveExistente(producto.Clave))
                    {
                        ModelState.AddModelError("Clave", "La clave ya existe. Por favor use otra.");
                        ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
                        return View(producto);
                    }

                    _productoService.CrearProducto(producto);
                    TempData["SuccessMessage"] = "Producto creado exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear el producto: " + ex.Message);
                }
            }

            ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
            return View(producto);
        }

        // GET: Producto/Edit/5 - Formulario de edición
        public IActionResult Edit(int id)
        {
            var producto = _productoService.ObtenerProductoConProveedores(id);
            if (producto == null)
            {
                return NotFound();
            }

            ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
            ViewBag.Proveedores = _proveedorService.ObtenerTodosProveedores();

            return View(producto);
        }

        // POST: Producto/Edit/5 - Actualizar producto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Producto producto)
        {
            if (id != producto.ProductoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si la clave ya existe (excluyendo el actual)
                    if (_productoService.VerificarClaveExistente(producto.Clave, producto.ProductoId))
                    {
                        ModelState.AddModelError("Clave", "La clave ya existe. Por favor use otra.");
                        ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
                        return View(producto);
                    }

                    _productoService.ActualizarProducto(producto);
                    TempData["SuccessMessage"] = "Producto actualizado exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar el producto: " + ex.Message);
                }
            }

            ViewBag.TiposProducto = _tipoProductoService.ObtenerTodosTiposProducto();
            return View(producto);
        }

        // GET: Producto/Delete/5 - Confirmación de eliminación
        public IActionResult Delete(int id)
        {
            var producto = _productoService.ObtenerProductoPorId(id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: Producto/Delete/5 - Eliminar producto
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _productoService.EliminarProducto(id);
                TempData["SuccessMessage"] = "Producto eliminado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al eliminar el producto: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Producto/AgregarProveedor - Agregar proveedor a producto (AJAX)
        [HttpPost]
        public IActionResult AgregarProveedor(int productoId, int proveedorId, string claveProveedor, decimal costo)
        {
            try
            {
                _productoService.AgregarProveedorAProducto(productoId, proveedorId, claveProveedor, costo);
                return Json(new { success = true, message = "Proveedor agregado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // POST: Producto/EliminarProveedor - Eliminar proveedor de producto (AJAX)
        [HttpPost]
        public IActionResult EliminarProveedor(int productoProveedorId)
        {
            try
            {
                _productoService.EliminarProveedorDeProducto(productoProveedorId);
                return Json(new { success = true, message = "Proveedor eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // Error handling
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

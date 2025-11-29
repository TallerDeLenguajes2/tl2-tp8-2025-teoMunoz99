using Microsoft.AspNetCore.Mvc;
using Models;
using ViewModels;

public class ProductoController : Controller
{
    IProductoRepository _productoRepository;

    public ProductoController(IProductoRepository _produ)
    {
        _productoRepository = _produ;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productos = _productoRepository.ListarProductos();
        return View(productos);
    }

    [HttpGet]
    public IActionResult DetallesProducto(int id)
    {
        var producto = _productoRepository.ObtenerProductoPorID(id);
        return View(producto);
    }

    [HttpGet]
    public IActionResult EditarProducto(int id)
    {
        var producto = _productoRepository.ObtenerProductoPorID(id);

        if (producto == null) return NotFound();

        var productoVM = new ProductoViewModel
        {
            IdProducto = producto.IDProducto,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio
        };

        return View(productoVM);
    }
    [HttpPost]
    public IActionResult EditarProducto(int id, ProductoViewModel productoVM)
    {
        if (id != productoVM.IdProducto)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(productoVM);
        }

        var productoEditado = new Producto
        {
            IDProducto = productoVM.IdProducto,
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        };

        _productoRepository.ModificarProducto(productoEditado.IDProducto, productoEditado.Descripcion, productoEditado.Precio);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult EliminarProducto(int id)
    {
        var producto = _productoRepository.ObtenerProductoPorID(id);
        return View(producto);
    }

    [HttpPost, ActionName("EliminarProducto")]
    public IActionResult EliminarProductoConfirmado(int id)
    {
        _productoRepository.EliminarProductoPorID(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult CrearProducto()
    {
        return View(new ProductoViewModel());
    }

    [HttpPost]
    public IActionResult CrearProducto(ProductoViewModel productoVM)
    {
        if (!ModelState.IsValid)
        {
            return View(productoVM);
        }

        var nuevoProducto = new Producto
        {
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        };

        _productoRepository.CrearProducto(nuevoProducto);
        return RedirectToAction(nameof(Index));
    }
}
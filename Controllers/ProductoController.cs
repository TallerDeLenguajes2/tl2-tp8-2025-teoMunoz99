using Microsoft.AspNetCore.Mvc;
using Models;
using ViewModels;
public class ProductoController : Controller
{
    private readonly IProductoRepository _productoRepository;
    private readonly IAuthenticationService _authService; 

    public ProductoController(IProductoRepository _produ, IAuthenticationService authService) 
    {
        _productoRepository = _produ;
        _authService = authService;
    }

    // -----------------------------------------------------------
    // LÓGICA DE AUTORIZACIÓN (Solo Administrador)
    // -----------------------------------------------------------

    private IActionResult CheckAdminPermissions()
    {
        // 1. No logueado? -> redirige al login [cite: 282]
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        // 2. No es Administrador? -> Acceso Denegado [cite: 283]
        if (!_authService.HasAccessLevel("Administrador"))
        {
            // Redirigimos a la acción de error dentro de este mismo controlador
            return RedirectToAction(nameof(AccesoDenegado));
        }

        return null; // Permiso concedido
    }

    // Acción de Acceso Denegado [cite: 251]
    public IActionResult AccesoDenegado()
    {
        return View();
    }

    // -----------------------------------------------------------
    // ACCIONES CRUD (APLICACIÓN DE SEGURIDAD)
    // -----------------------------------------------------------

    [HttpGet]
    public IActionResult Index()
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var productos = _productoRepository.ListarProductos();
        return View(productos);
    }

    [HttpGet]
    public IActionResult DetallesProducto(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var producto = _productoRepository.ObtenerProductoPorID(id);
        return View(producto);
    }

    [HttpGet]
    public IActionResult EditarProducto(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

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
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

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
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var producto = _productoRepository.ObtenerProductoPorID(id);
        return View(producto);
    }

    [HttpPost, ActionName("EliminarProducto")]
    public IActionResult EliminarProductoConfirmado(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        _productoRepository.EliminarProductoPorID(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult CrearProducto()
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        return View(new ProductoViewModel());
    }

    [HttpPost]
    public IActionResult CrearProducto(ProductoViewModel productoVM)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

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

/*using Microsoft.AspNetCore.Mvc;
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
}*/
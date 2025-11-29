using Microsoft.AspNetCore.Mvc;
using Models;
using ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

public class PresupuestoController : Controller
{
    private readonly IPresupuestoRepository _presupuestoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IAuthenticationService _authService;

    public PresupuestoController(IPresupuestoRepository _presu, IProductoRepository _produ, IAuthenticationService authService)
    {
        _presupuestoRepository = _presu;
        _productoRepository = _produ;
        _authService = authService;
    }

    // metodos de para chequeo de Permisos

    private IActionResult CheckReadPermissions()
    {
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        if (!(_authService.HasAccessLevel("Administrador") || _authService.HasAccessLevel("Cliente")))
        {
            return RedirectToAction(nameof(AccesoDenegado));
        }
        return null;
    }

    private IActionResult CheckAdminPermissions()
    {
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        if (!_authService.HasAccessLevel("Administrador"))
        {
            return RedirectToAction(nameof(AccesoDenegado));
        }

        return null;
    }

    public IActionResult AccesoDenegado()
    {
        return View();
    }

    //------------------------------------------------------------------
    // Acciones de Escritura/Modificación - Requieren CheckAdminPermissions
    //------------------------------------------------------------------

    [HttpGet]
    public IActionResult CrearPresupuesto()
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        return View(new PresupuestoViewModel());
    }

    [HttpPost]
    public IActionResult CrearPresupuesto(PresupuestoViewModel presupuestoVM)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        if (presupuestoVM.FechaCreacion > DateTime.Today)
        {
            ModelState.AddModelError("FechaCreacion", "La fecha no puede ser futura");
        }

        if (!ModelState.IsValid)
        {
            return View(presupuestoVM);
        }

        var nuevoPresupuesto = new Presupuesto
        {
            NombreDestinatario = presupuestoVM.NombreDestinatario,
            FechaCreacion = presupuestoVM.FechaCreacion,
            Detalle = new List<PresupuestoDetalle>()
        };

        _presupuestoRepository.CrearPresupuesto(nuevoPresupuesto);
        return RedirectToAction(nameof(Index));
    }

    //------------------------------------------------------------------
    // Acciones de Lectura - Requieren CheckReadPermissions
    //------------------------------------------------------------------

    [HttpGet]
    public IActionResult Index()
    {
        var securityCheck = CheckReadPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var presupuestos = _presupuestoRepository.ListarPresupuestos();
        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult DetallesPresupuesto(int id)
    {
        var securityCheck = CheckReadPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var presupuesto = _presupuestoRepository.ObtenerPresupuestoPorID(id);
        return View(presupuesto);
    }

    //------------------------------------------------------------------
    // Continuación de Acciones de Escritura/Modificación - Requieren CheckAdminPermissions
    //------------------------------------------------------------------

    [HttpGet]
    public IActionResult EditarPresupuesto(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var presupuesto = _presupuestoRepository.ObtenerPresupuestoPorID(id);

        if (presupuesto == null) return NotFound();

        var presupuestoVM = new PresupuestoViewModel
        {
            IdPresupuesto = presupuesto.IDPresupuesto,
            NombreDestinatario = presupuesto.NombreDestinatario,
            FechaCreacion = presupuesto.FechaCreacion
        };

        return View(presupuestoVM);
    }

    [HttpPost]
    public IActionResult EditarPresupuesto(int id, PresupuestoViewModel presupuestoVM)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        if (id != presupuestoVM.IdPresupuesto)
        {
            return NotFound();
        }

        if (presupuestoVM.FechaCreacion > DateTime.Today)
        {
            ModelState.AddModelError("FechaCreacion", "La fecha no puede ser futura");
        }

        if (!ModelState.IsValid)
        {
            return View(presupuestoVM);
        }

        var presupuestoEditado = new Presupuesto
        {
            IDPresupuesto = presupuestoVM.IdPresupuesto,
            NombreDestinatario = presupuestoVM.NombreDestinatario,
            FechaCreacion = presupuestoVM.FechaCreacion
        };

        _presupuestoRepository.ModificarPresupuesto(presupuestoEditado);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult EliminarPresupuesto(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var presupuesto = _presupuestoRepository.ObtenerPresupuestoPorID(id);
        return View(presupuesto);
    }

    [HttpPost, ActionName("EliminarPresupuesto")]
    public IActionResult EliminarPresupuestoConfirmado(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        _presupuestoRepository.EliminarPresupuestoPorID(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AgregarProducto(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        var productos = _productoRepository.ListarProductos();

        var model = new AgregarProductoViewModel
        {
            IdPresupuesto = id,
            ListaProductos = new SelectList(productos, "IDProducto", "Descripcion")
        };

        return View(model);
    }

    //SIN VALIDACIONES
    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        _presupuestoRepository.AgregarProductoAPresupuesto(model.IdPresupuesto, model.IdProducto, model.Cantidad);
        return RedirectToAction("DetallesPresupuesto", new { id = model.IdPresupuesto });
    }

    // CON VALIDACIONES
    /*
    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null)
        {
            return securityCheck;
        }

        if (!ModelState.IsValid)
        {
            var productos = _productoRepository.ListarProductos();
            model.ListaProductos = new SelectList(productos, "IDProducto", "Descripcion");
            return View(model);
        }

        _presupuestoRepository.AgregarProductoAPresupuesto(model.IdPresupuesto, model.IdProducto, model.Cantidad);
        return RedirectToAction("DetallesPresupuesto", new { id = model.IdPresupuesto });
    }
    */
}


/*using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Models;
using ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

public class PresupuestoController : Controller
{
    private readonly IPresupuestoRepository _presupuestoRepository;
    private readonly IProductoRepository _productoRepository;

    private readonly IAuthenticationService _authService;

    public PresupuestoController(IPresupuestoRepository _presu, IProductoRepository _produ, IAuthenticationService authService)
    {
        _presupuestoRepository = _presu;
        _productoRepository = _produ;
        _authService = authService;
    }

    [HttpGet]
    public IActionResult CrearPresupuesto()
    {
        return View(new PresupuestoViewModel());
    }

    [HttpPost]
    public IActionResult CrearPresupuesto(PresupuestoViewModel presupuestoVM)
    {
        if (presupuestoVM.FechaCreacion > DateTime.Today)
        {
            ModelState.AddModelError("FechaCreacion", "La fecha no puede ser futura");
        }

        if (!ModelState.IsValid)
        {
            return View(presupuestoVM);
        }

        var nuevoPresupuesto = new Presupuesto
        {
            NombreDestinatario = presupuestoVM.NombreDestinatario,
            FechaCreacion = presupuestoVM.FechaCreacion,
            Detalle = new List<PresupuestoDetalle>()
        };

        _presupuestoRepository.CrearPresupuesto(nuevoPresupuesto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Index()
    {
        var presupuestos = _presupuestoRepository.ListarPresupuestos();
        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult DetallesPresupuesto(int id)
    {
        var presupuesto = _presupuestoRepository.ObtenerPresupuestoPorID(id);
        return View(presupuesto);
    }

    [HttpGet]
    public IActionResult EditarPresupuesto(int id)
    {
        var presupuesto = _presupuestoRepository.ObtenerPresupuestoPorID(id);

        if (presupuesto == null) return NotFound();

        var presupuestoVM = new PresupuestoViewModel
        {
            IdPresupuesto = presupuesto.IDPresupuesto,
            NombreDestinatario = presupuesto.NombreDestinatario,
            FechaCreacion = presupuesto.FechaCreacion
        };

        return View(presupuestoVM);
    }

    [HttpPost]
    public IActionResult EditarPresupuesto(int id, PresupuestoViewModel presupuestoVM)
    {
        if (id != presupuestoVM.IdPresupuesto)
        {
            return NotFound();
        }

        if (presupuestoVM.FechaCreacion > DateTime.Today)
        {
            ModelState.AddModelError("FechaCreacion", "La fecha no puede ser futura");
        }

        if (!ModelState.IsValid)
        {
            return View(presupuestoVM);
        }

        var presupuestoEditado = new Presupuesto
        {
            IDPresupuesto = presupuestoVM.IdPresupuesto,
            NombreDestinatario = presupuestoVM.NombreDestinatario,
            FechaCreacion = presupuestoVM.FechaCreacion
        };

        _presupuestoRepository.ModificarPresupuesto(presupuestoEditado);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult EliminarPresupuesto(int id)
    {
        var presupuesto = _presupuestoRepository.ObtenerPresupuestoPorID(id);
        return View(presupuesto);
    }
    [HttpPost, ActionName("EliminarPresupuesto")]
    public IActionResult EliminarPresupuestoConfirmado(int id)
    {
        _presupuestoRepository.EliminarPresupuestoPorID(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AgregarProducto(int id)
    {
        var productos = _productoRepository.ListarProductos();

        var model = new AgregarProductoViewModel
        {
            IdPresupuesto = id,
            ListaProductos = new SelectList(productos, "IDProducto", "Descripcion")
        };

        return View(model);
    }

    //SIN VALIDACIONES
    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        _presupuestoRepository.AgregarProductoAPresupuesto(model.IdPresupuesto, model.IdProducto, model.Cantidad);
        return RedirectToAction("DetallesPresupuesto", new { id = model.IdPresupuesto });
    }

    // CON VALIDACIONES
    /*
    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var productos = _productoRepository.ListarProductos();
            model.ListaProductos = new SelectList(productos, "IDProducto", "Descripcion");
            return View(model);
        }

        _presupuestoRepository.AgregarProductoAPresupuesto(model.IdPresupuesto, model.IdProducto, model.Cantidad);
        return RedirectToAction("DetallesPresupuesto", new { id = model.IdPresupuesto });
    }
    */
/*

private IActionResult CheckReadPermissions()
{
    if (!_authService.IsAuthenticated())
    {
        return RedirectToAction("Index", "Login");
    }

    if (!(_authService.HasAccessLevel("Administrador") || _authService.HasAccessLevel("Cliente")))
    {
        return RedirectToAction(nameof(AccesoDenegado));
    }
    return null;
}
private IActionResult CheckAdminPermissions()
{
    if (!_authService.IsAuthenticated())
    {
        return RedirectToAction("Index", "Login");
    }

    if (!_authService.HasAccessLevel("Administrador"))
    {
        return RedirectToAction(nameof(AccesoDenegado));
    }

    return null;
}

}
*/
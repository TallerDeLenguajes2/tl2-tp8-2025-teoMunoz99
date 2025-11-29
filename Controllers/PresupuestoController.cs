using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Models;
using ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

public class PresupuestoController : Controller
{
    private readonly IPresupuestoRepository _presupuestoRepository;
    private readonly IProductoRepository _productoRepository;

    public PresupuestoController(IPresupuestoRepository _presu, IProductoRepository _produ)
    {
        _presupuestoRepository = _presu;
        _productoRepository = _produ;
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
}
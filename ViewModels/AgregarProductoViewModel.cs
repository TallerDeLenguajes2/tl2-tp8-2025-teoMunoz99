//SIN VALIDACIONES
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ViewModels
{
    public class AgregarProductoViewModel
    {
        public int IdPresupuesto { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public SelectList ListaProductos { get; set; }
    }

}

//CON VALIDACIONES

/*
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ViewModels
{
    public class AgregarProductoViewModel
    {
        public int IdPresupuesto { get; set; }

        [Display(Name = "Producto a agregar")]
        [Required(ErrorMessage = "Debe seleccionar un producto")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido")]
        public int IdProducto { get; set; }

        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        public SelectList ListaProductos { get; set; }
    }
}
*/
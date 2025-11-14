using System.ComponentModel.DataAnnotations;

namespace ViewModels
{
    public class ProductoViewModel
    {
        public int IdProducto { get; set; }

        [Display(Name = "Descripción del Producto")]
        [Required(ErrorMessage = "La descripcion es obligatoria")]
        [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres")]
        public string Descripcion { get; set; }

        [Display(Name = "Precio Unitario")]
        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public int Precio { get; set; }
    }
}
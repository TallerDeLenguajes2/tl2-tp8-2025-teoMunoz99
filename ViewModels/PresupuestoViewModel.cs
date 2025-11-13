using System.ComponentModel.DataAnnotations;

namespace ViewModels
{
    public class PresupuestoViewModel
    {
        public int IdPresupuesto { get; set; }

        [Display(Name = "Nombre del Destinatario")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreDestinatario { get; set; }

        [Display(Name = "Fecha de Creación")]
        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaCreacion { get; set; }
    }
}
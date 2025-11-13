namespace Models
{
    public class Presupuesto
    {
        public int IDPresupuesto { get; set; }
        public string NombreDestinatario { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<PresupuestoDetalle> Detalle { get; set; }

        int MontoPresupuesto()
        {
            int montoTotal = 0;

            foreach (var item in Detalle)
            {
                int montoProducto = item.Producto.Precio * item.Cantidad;
                montoTotal = montoTotal + montoProducto;
            }
            return montoTotal;
        }

        int MontoPresupuestoConIva()
        {
            int iva = 21;
            return MontoPresupuesto() + (MontoPresupuesto() * iva) / 100;
        }
        int CantidadProductos()
        {
            int contador = 0;
            foreach (var item in Detalle)
            {
                contador = contador + item.Cantidad;
            }
            return contador;
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public string Vendedor { get; set; }
        public string Cliente { get; set; }
        public string Producto { get; set; }
        public string Categoria { get; set; }
        public string Valor { get; set; }
        public string MetodoPago { get; set; }
        public DateTime Fecha { get; set; }
        public int Envio { get; set; }
        public int Descuento { get; set; }
        public string Garantia { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Sale
    {
        protected decimal _valorUnitario; // Valor unitario del producto
        public virtual decimal CalculateTotal() // Método virtual para calcular el total de la venta
        {
            return 0;
        }
    }

    internal class RetailSale : Sale
    {
        public override decimal CalculateTotal() // Implementación específica para ventas minoristas
        {
            // Lógica para calcular el total de una venta minorista
            return _valorUnitario; // Aquí se podría agregar lógica adicional, como descuentos o impuestos+ 
        }
    }

    internal class WholesaleSale : Sale
    {
        public override decimal CalculateTotal() // Implementación específica para ventas al por mayor
        {
            // Lógica para calcular el total de una venta al por mayor
            return _valorUnitario * 0.9m; // Aquí se podría agregar lógica adicional, como descuentos por volumen
        }

    }

    internal class Problema5
    {
        public decimal ObtenerImporteFinal (Sale sale)
        {
            return sale.CalculateTotal();
        }
    }
}

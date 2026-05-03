using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, decimal unitPrice, int quantity)
        {
            decimal total = 0;

            if (quantity > 0)
            {
                total = quantity * unitPrice;
            }

            var anonima = new { Code = productCode, Description = productDescription, Price = unitPrice, Quantity = quantity, Total = total };
            return $"{anonima.Code}-{anonima.Description}-{anonima.Total}";
        }
    }
}
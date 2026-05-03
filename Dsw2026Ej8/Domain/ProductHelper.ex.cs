using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    public partial class ProductHelper
    {
        public const string Tienda = "Tienda de Electronica";

        public bool ValidarPrecio(decimal price)
        {
            return price >= 0;
        }
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema6
    {
        public string NormalizarCodigoProducto(string? code)/* El método debe retornar el código de producto normalizado, es decir, sin espacios, en mayúsculas y 
                                                             * con guiones en lugar de espacios. Si el código es nulo, debe retornar "SIN-CODIGO". */
        {
            return code.ToProductCode();
        }            
    }
}

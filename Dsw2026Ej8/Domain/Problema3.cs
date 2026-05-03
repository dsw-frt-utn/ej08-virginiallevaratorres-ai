using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Product()
    {
        public string _description;
        public void SetDescription(string description)
        {
            this._description = description;
        }
    }

    internal class Problema3
    {
        public string CompararCopias (int originalValue, Product product)
        {
            int copyValue = originalValue; // Se crea una copia del valor original
            copyValue ++;
            Product _product = product;// Se crea una copia de la referencia al producto
            _product.SetDescription("Producto modificado");// Se modifica la descripción del producto a través de la copia de la referencia
            return $"Valor original: {originalValue}, Valor copia: {copyValue}, Descripción del producto: {product._description}";

        }
    }
}

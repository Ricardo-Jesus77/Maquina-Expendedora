/*
use string para el nombre porque maneja texto

use double para el precio porque permite usar decimales

use int para el stock porque las existencias siempre son numeros enteros

el encapsulamiento lo aplique dejando las variables dentro de la clase
y evitando que el menu cambie el stock directamente
solo se puede modificar usando comprar o abastecer
asi siempre pasan primero las validaciones
*/

using System;

namespace MaquinaExpendedora
{
    class Producto
    {
        string nombre;
        double precio;
        int stock;

        public Producto(string n, double p, int s)
        {
            nombre = n;
            precio = p;
            stock = s;
        }

        public string VerNombre()
        {
            return nombre;
        }

        public double VerPrecio()
        {
            return precio;
        }

        public int VerStock()
        {
            return stock;
        }

        public bool Comprar(int cant)
        {
            if (cant > stock || cant <= 0)
            {
                return false;
            }

            stock = stock - cant;

            return true;
        }

        public void Abastecer(int cant)
        {
            if (cant > 0)
            {
                stock = stock + cant;
            }

            return;
        }

        public double Total(int cant)
        {
            return precio * cant;
        }
    }
}
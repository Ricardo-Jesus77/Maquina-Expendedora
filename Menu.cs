using System;
using System.Collections.Generic;

namespace MaquinaExpendedora
{
    class Menu
    {
        List<Producto> productos = new List<Producto>();

        public Menu()
        {
            productos.Add(new Producto("Monster", 38.5, 10));
            productos.Add(new Producto("Coca Cola", 20, 15));
            productos.Add(new Producto("Sabritas", 18, 8));
            productos.Add(new Producto("Galletas", 14, 12));
        }

        public void Iniciar()
        {
            int op = -1;

            while (op != 0)
            {
                Console.Clear();

                Console.WriteLine("MAQUINA EXPENDEDORA\n");

                Mostrar();

                Console.WriteLine("\n1 Comprar");
                Console.WriteLine("2 Abastecer");
                Console.WriteLine("0 Salir");

                Console.Write("\nOpcion: ");
                op = Convert.ToInt32(Console.ReadLine());

                if (op == 1)
                {
                    ComprarProducto();
                }

                if (op == 2)
                {
                    AbastecerProducto();
                }
            }

            return;
        }

        public void Mostrar()
        {
            for (int i = 0; i < productos.Count; i++)
            {
                Console.WriteLine(
                    (i + 1) + " " +
                    productos[i].VerNombre() +
                    " Precio: " +
                    productos[i].VerPrecio() +
                    " Stock: " +
                    productos[i].VerStock()
                );
            }

            return;
        }

        public void ComprarProducto()
        {
            Console.Write("\nProducto: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Cantidad: ");
            int cant = Convert.ToInt32(Console.ReadLine());

            if (id < 1 || id > productos.Count)
            {
                Console.WriteLine("Producto no valido");

                return;
            }

            bool compra = productos[id - 1].Comprar(cant);

            if (compra == true)
            {
                Console.WriteLine("Compra hecha");
                Console.WriteLine("Total: " + productos[id - 1].Total(cant));
            }
            else
            {
                Console.WriteLine("No hay suficiente stock");
            }

            return;
        }

        public void AbastecerProducto()
        {
            Console.Write("\nProducto: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Cantidad: ");
            int cant = Convert.ToInt32(Console.ReadLine());

            if (id < 1 || id > productos.Count)
            {
                Console.WriteLine("Producto no valido");

                return;
            }

            productos[id - 1].Abastecer(cant);

            Console.WriteLine("Stock actualizado");

            return;
        }
    }
}
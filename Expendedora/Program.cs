namespace Expendedora
{
    class Producto
    {
        private string nombre;
        private decimal precio;
        private int existencia;
        public string Nombre
        {
            get { return nombre; }
        }

        public decimal Precio
        {
            get { return precio; }
        }

        public int Existencia
        {
            get { return existencia; }
        }

        
        public Producto(string nombre, decimal precio, int existencia)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

       
        public void Comprar(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            if (cantidad > existencia)
            {
                Console.WriteLine("No hay suficiente inventario.");
                return;
            }

            decimal total = cantidad * precio;
            existencia -= cantidad;

            Console.WriteLine("Compra realizada correctamente.");
            Console.WriteLine("Total a pagar: $" + total);
        }

        
        public void Abastecer(int cantidad)
        {
            if (cantidad > 0)
            {
                existencia += cantidad;
                Console.WriteLine("Inventario actualizado.");
            }
            else
            {
                Console.WriteLine("Cantidad inválida.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            List<Producto> productos = new List<Producto>()
            {
                new Producto("Coca cola", 20.50m, 10),
                new Producto("Sabritas", 18.00m, 8),
                new Producto("Chocolate", 15.50m, 5),
                new Producto("Jugo jumex", 12.00m, 12)
            };

            int opcion = 0;

            do
            {
                Console.WriteLine("\n===== MAQUINA EXPENDEDORA =====");
                Console.WriteLine("1. Ver productos");
                Console.WriteLine("2. Comprar producto");
                Console.WriteLine("3. Abastecer producto");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        MostrarProductos(productos);
                        break;

                    case 2:
                        MostrarProductos(productos);

                        Console.Write("Seleccione el número del producto: ");
                        int indiceCompra = Convert.ToInt32(Console.ReadLine()) - 1;

                        if (indiceCompra >= 0 && indiceCompra < productos.Count)
                        {
                            Console.Write("Cantidad a comprar: ");
                            int cantidad = Convert.ToInt32(Console.ReadLine());

                            productos[indiceCompra].Comprar(cantidad);
                        }
                        else
                        {
                            Console.WriteLine("Producto inválido.");
                        }
                        break;

                    case 3:
                        MostrarProductos(productos);

                        Console.Write("Seleccione el número de un producto: ");
                        int indiceAbastecer = Convert.ToInt32(Console.ReadLine()) - 1;

                        if (indiceAbastecer >= 0 && indiceAbastecer < productos.Count)
                        {
                            Console.Write("Cantidad a agregar: ");
                            int cantidadAgregar = Convert.ToInt32(Console.ReadLine());

                            productos[indiceAbastecer].Abastecer(cantidadAgregar);
                        }
                        else
                        {
                            Console.WriteLine("Producto inválido.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 4);
        }

        
        static void MostrarProductos(List<Producto> productos)
        {
            Console.WriteLine("\n= PRODUCTOS DISPONIBLES =");

            for (int i = 0; i < productos.Count; i++)
            {
                Console.WriteLine(
                    (i + 1) + ". " +
                    productos[i].Nombre +
                    " | Precio $:" + productos[i].Precio +
                    " | Existencia: " + productos[i].Existencia
                );
            }
        }
    }


}

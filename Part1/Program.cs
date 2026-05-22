string[] productos = new string[10];
double[] precios = new double[10];
int[] cantidades = new int[10];

int contador = 0;
int opcion;

do
{
    Console.Clear();

    Console.WriteLine("===== MENU =====");
    Console.WriteLine("1. Registrar productos");
    Console.WriteLine("2. Mostrar productos");
    Console.WriteLine("3. Calcular total vendido");
    Console.WriteLine("4. Mostrar producto mas vendido");
    Console.WriteLine("5. Mostrar promedio de ventas");
    Console.WriteLine("6. Salir");

    // VALIDACION MENU
    try
    {
        Console.Write("\nSeleccione una opcion: ");
        opcion = Convert.ToInt32(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Error. Debe ingresar un numero.");
        opcion = 0;
    }

    // REGISTRAR PRODUCTOS
    if (opcion == 1)
    {
        if (contador < 10)
        {
            Console.Write("Nombre del producto: ");
            productos[contador] = Console.ReadLine();

            // VALIDACION PRECIO
            bool precioValido = false;

            while (precioValido == false)
            {
                try
                {
                    Console.Write("Precio: ");
                    precios[contador] = Convert.ToDouble(Console.ReadLine());

                    if (precios[contador] >= 0)
                    {
                        precioValido = true;
                    }
                    else
                    {
                        Console.WriteLine("El precio no puede ser negativo.");
                    }
                }
                catch
                {
                    Console.WriteLine("Error. Ingrese un numero valido.");
                }
            }

            // VALIDACION CANTIDAD
            bool cantidadValida = false;

            while (cantidadValida == false)
            {
                try
                {
                    Console.Write("Cantidad vendida: ");
                    cantidades[contador] = Convert.ToInt32(Console.ReadLine());

                    if (cantidades[contador] >= 0)
                    {
                        cantidadValida = true;
                    }
                    else
                    {
                        Console.WriteLine("La cantidad no puede ser negativa.");
                    }
                }
                catch
                {
                    Console.WriteLine("Error. Ingrese un numero entero.");
                }
            }

            contador++;

            Console.WriteLine("\nProducto registrado correctamente.");
        }
        else
        {
            Console.WriteLine("\nLimite de productos alcanzado.");
        }
    }

    // MOSTRAR PRODUCTOS
    else if (opcion == 2)
    {
        if (contador == 0)
        {
            Console.WriteLine("\nNo hay productos registrados.");
        }
        else
        {
            Console.WriteLine("\nProducto\tPrecio\tCantidad");

            for (int i = 0; i < contador; i++)
            {
                Console.WriteLine(productos[i] + "\t\t" + precios[i] + "\t" + cantidades[i]);
            }
        }
    }

    // TOTAL VENDIDO
    else if (opcion == 3)
    {
        double total = 0;

        for (int i = 0; i < contador; i++)
        {
            total = total + (precios[i] * cantidades[i]);
        }

        Console.WriteLine("\nTotal vendido: $" + total);
    }

    // PRODUCTO MAS VENDIDO
    else if (opcion == 4)
    {
        if (contador == 0)
        {
            Console.WriteLine("\nNo hay productos registrados.");
        }
        else
        {
            int mayor = cantidades[0];
            int posicion = 0;

            for (int i = 1; i < contador; i++)
            {
                if (cantidades[i] > mayor)
                {
                    mayor = cantidades[i];
                    posicion = i;
                }
            }

            Console.WriteLine("\nProducto mas vendido:");
            Console.WriteLine("Nombre: " + productos[posicion]);
            Console.WriteLine("Cantidad vendida: " + cantidades[posicion]);
        }
    }

    // PROMEDIO
    else if (opcion == 5)
    {
        if (contador == 0)
        {
            Console.WriteLine("\nNo hay productos registrados.");
        }
        else
        {
            double total = 0;

            for (int i = 0; i < contador; i++)
            {
                total = total + (precios[i] * cantidades[i]);
            }

            double promedio = total / contador;

            Console.WriteLine("\nPromedio de ventas: $" + promedio);
        }
    }

    // SALIR
    else if (opcion == 6)
    {
        Console.WriteLine("\nFin del programa.");
    }

    else
    {
        Console.WriteLine("\nOpcion incorrecta.");
    }

    Console.WriteLine("\nPresione una tecla para continuar...");
    Console.ReadKey();

} while (opcion != 6);

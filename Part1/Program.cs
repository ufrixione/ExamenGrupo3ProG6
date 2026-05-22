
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

        Console.Write("\nSeleccione una opcion: ");
        opcion = Convert.ToInt32(Console.ReadLine());

        if (opcion == 1)
        {
            if (contador < 10)
            {
                Console.Write("Nombre del producto: ");
                productos[contador] = Console.ReadLine()!;

                Console.Write("Precio: ");
                precios[contador] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Cantidad vendida: ");
                cantidades[contador] = Convert.ToInt32(Console.ReadLine());

                contador++;

                Console.WriteLine("\nProducto registrado.");
            }
            else
            {
                Console.WriteLine("\nLimite de productos alcanzado.");
            }
        }

        else if (opcion == 2)
        {
            Console.WriteLine("\nProducto\tPrecio\tCantidad");

            for (int i = 0; i < contador; i++)
            {
                Console.WriteLine(productos[i] + "\t\t" + precios[i] + "\t" + cantidades[i]);
            }
        }
}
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


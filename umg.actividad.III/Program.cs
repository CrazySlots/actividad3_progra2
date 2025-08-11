using System;
using System.Runtime.ExceptionServices;
// See https://aka.ms/new-console-template for more information
class Producto
{
    public string Nombre { get; set; } = "";
    public double Precio { get; set; }
    public int Cantidad { get; set; }

    public void mostrarProducto()
    {
        Console.WriteLine(" ----------------");
        Console.WriteLine($" Nombre: {Nombre}");
        Console.WriteLine($" Precio: {Precio}");
        Console.WriteLine($" Cantidad: {Cantidad}");
        Console.WriteLine(" -----------------");

    }

    public void calcularProducto()
    {
        Console.WriteLine($" El total del producto {Nombre} es {Precio * Convert.ToDouble(Cantidad)}");
    }
    public string escribir()
    {

        return $"El producto {Nombre} con el precio{Precio} y la cantidad {Cantidad} \n";
    }


    
}


internal class Program
{
    public List<Producto> productos = new List<Producto>();
    public void agregarProducto()
    {
        Producto producto = new Producto();
        Console.WriteLine("----------------------------------- ");
        Console.WriteLine(" Ingresa el nombre del producto ");
        producto.Nombre = Console.ReadLine() ?? throw new ArgumentException();
        Console.WriteLine(" Ingresa el precio del producto ");
        producto.Precio = double.Parse(Console.ReadLine() ?? throw new ArgumentException());
        Console.WriteLine(" Ingresa la cantidad del producto ");
        producto.Cantidad = int.Parse(Console.ReadLine() ?? throw new ArgumentException());
        productos.Add(producto);
        Console.WriteLine(" Guardado ");
        Console.WriteLine(" ");



    }
    public void mostratProductos()
    {
        if (productos.Count == 0)
        {
            Console.WriteLine(" No hay produsctos a mostrar ");
            return;
        } else {
            foreach (var producto in productos) {
                producto.mostrarProducto();
            }
        }
    }
    public void calcularTotal()
    {
        if (productos.Count == 0)
        {
            Console.WriteLine(" No hay produsctos a calcular ");
            return;
        } else {
            foreach (var producto in productos) {
                producto.calcularProducto();
            }
        }
    }
    public void guardarProductos()
    {
        string filePath = "C:\\Users\\diegu\\Documents\\2025\\Programación 2\\Activida 3\\actividad3_progra2\\umg.actividad.III\\productos.txt";
        string content = "";
        if (productos.Count == 0)
        {
            Console.WriteLine(" No hay produsctos a calcular ");
            return;
        } else {
            foreach (var producto in productos) {
                content = content +producto.escribir();
            }
        }

        try
        {
            File.WriteAllText(filePath, content);
            Console.WriteLine("Content written to file successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing to file: {ex.Message}");
        }
        Console.WriteLine(" Archivo guardado");
    }
    public static void Main(string[] args)
{
    Program p = new Program();
    int opcion = 0;
    while (opcion != 5)
    {
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine(" Menu de productos ");
        Console.WriteLine(" 1. Agregar productos");
        Console.WriteLine(" 2. Mostrar todos los productos");
        Console.WriteLine(" 3. Calcular el total a pagar");
        Console.WriteLine(" 4. Guardar los productos en un archivo de texto");
        Console.WriteLine(" 5. Salir del sistema");
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine(" Ingresa el numero de la opcion: ");
        opcion = int.Parse(Console.ReadLine() ?? throw new ArgumentException());

        switch (opcion)
        {
            case 1:
                p.agregarProducto();
                break;
            case 2:
                p.mostratProductos();
                break;
            case 3:
                p.calcularTotal();
                break;
            case 4:
                p.guardarProductos();
                break;
            case 5:
                Console.WriteLine("Saliendo...");
                break;
        }
    }
}
    
}
using System;
using System.Runtime.ExceptionServices;
// See https://aka.ms/new-console-template for more information
class Producto
{
    private string Nombre { get; set; } = "";
    private double Precio { get; set; }
    private int Cantidad { get; set; }



    
}


internal class Program
{
    public List<Producto> productos = new List < Producto >();
    static void Main(string[] args)
    {

        int opcion = 0;
        while (opcion != 5)
        {

            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine(" Menu de productos ");
            Console.WriteLine(" 1. Agregar produsctos");
            Console.WriteLine(" 2. Mostrar todos los productos");
            Console.WriteLine(" 3. Calcular el total a pagar");
            Console.WriteLine(" 4. Guarda los productos en un archivo de texto");
            Console.WriteLine(" 5. Salir del sistema");
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine(" Ingresa el numero de la opcion: ");
            opcion = int.Parse(Console.ReadLine() ?? throw new ArgumentException());

            switch (opcion)
            {
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    break;
            }
        }
    }
    public void agregarProducto()
    {
        string nombreProducto = "";
        double precioProducto = 0.0;
        int cantidadProducto = 0;
        Console.WriteLine("----------------------------------- ");
        Console.WriteLine(" Ingresa el nombre del producto ");
        nombreProducto = Console.ReadLine() ?? throw new ArgumentException();
        Console.WriteLine(" Ingresa el precio del producto ");
        precioProducto = double.Parse(Console.ReadLine()??throw new ArgumentException());
        Console.WriteLine(" Ingresa la cantidad del producto ");
        cantidadProducto = int.Parse(Console.ReadLine()??throw new ArgumentException());
        Console.WriteLine(" Guardado ");
        Console.WriteLine(" ");

    }
    public void mostratProductos()
    {

    }
    public void calcularTotal()
    {

    }
    public void guardarProductos()
    {
        
    }
}
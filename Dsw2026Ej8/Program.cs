namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //ejemplo ejercicio 1
        //ProductHelper helper = new ProductHelper();
        //string resultado = helper.ObtenerEtiquetaProducto(12345, "Teclado", 15000);
        //Console.WriteLine(resultado);

        //Ejemplo ejercicio 2
        //Problema2 p = new Problema2();
        //string resultado = p.CrearResumenVenta(1001, "Mouse", 2, 5000);
        //Console.WriteLine(resultado);

        //Ejemplo ejercico 3
        Problema3 p = new Problema3();
        Product prod = new Product("Original");
        string resultado = p.CompararCopias(10, prod);
        Console.WriteLine(resultado);
        }
    }
}

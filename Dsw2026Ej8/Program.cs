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
        //Problema3 p = new Problema3();
        //Product prod = new Product("Original");
        //string resultado = p.CompararCopias(10, prod);
        //Console.WriteLine(resultado);

        //Problema4 p = new Problema4();
        // Caso normal
        //Console.WriteLine(p.CalcularPromedio(8, 6, 10)); 
        // resultado esperado→ 8

        // Con null
        //Console.WriteLine(p.CalcularPromedio(8, null, 10)); 
        // resultado → 9

        // Con valores inválidos
        //Console.WriteLine(p.CalcularPromedio(8, -2, 15)); 
        // resultdao→ 8

        // Todos null
        //Console.WriteLine(p.CalcularPromedio(null, null, null)); 
        // resultado→ 0

        //ejemplo ejercicio 5
        //Problema5 p = new Problema5();
        //Sale venta1 = new RetailSale(1000);
        //Sale venta2 = new WholesaleSale(1000);
        //Console.WriteLine(p.ObtenerImporteFinal(venta1)); // 1000
        //Console.WriteLine(p.ObtenerImporteFinal(venta2)); // 900


        //Ejemplo ejercicio 6
        Problema6 p = new Problema6();
        Console.WriteLine(p.NormalizarCodigoProducto(" ab 123 x "));
        Console.WriteLine(p.NormalizarCodigoProducto(null));
        }
    }
}

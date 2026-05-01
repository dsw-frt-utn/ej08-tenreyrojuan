namespace Dsw2026Ej8
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductHelper p = new ProductHelper();
            Console.WriteLine("Hello, World!");
            Console.WriteLine(p.ObtenerEtiquetaProducto(123,"Boludez",10000));

        }
    }
}

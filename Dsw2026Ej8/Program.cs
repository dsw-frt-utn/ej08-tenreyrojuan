using dsw2026ej8;

namespace Dsw2026Ej8
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //Punto 1//

            ProductHelper p1 = new ProductHelper();
            Console.WriteLine("Problema 1: ");
            Console.WriteLine(p1.ObtenerEtiquetaProducto(123,"Boludez",10000));
            Console.WriteLine();
            
            //Problema 2//

            Problema2 p2 = new Problema2();
            Console.WriteLine("Problema 2: ");
            Console.WriteLine(p2.CrearResumenVenta(123,"Boludez",0,2000));
            Console.WriteLine();
            
            //Problema 3//
            
            Product product = new Product();
            product.SetDescription("ValorOriginal");
            Problema3 p3= new Problema3();
            Console.WriteLine("Problema 3: ");
            Console.WriteLine(p3.CompararCopias(9,product));
            Console.WriteLine();

            //Problema 4//
            Problema4 p4 = new Problema4();
            Console.WriteLine("Problema 4: ");
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(0,0,0));//Promedio=0
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(11,11,11));//Promedio=0
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(-1,-1,-1));//Promedio=0
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(-1,1,-1));//Promedio=1
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(null,10,null));//Promedio=10
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(null,7,8));//Promedio=7.5
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(11,4,6));//Promedio=4
            Console.WriteLine("Promedio=" +p4.CalcularPromedio(null,null,null));//Promedio=0
            Console.WriteLine();
            
            //Problema 5// 

            RetailSale rs = new RetailSale();
            rs.SetImporte(12000.00m);
            WholesaleSale ws = new WholesaleSale();
            ws.SetImporte(20000);
            Problema5 p5 = new Problema5();
            Console.WriteLine("Problema 5:");
            Console.WriteLine(p5.ObtenerImporteFinal(rs));
            Console.WriteLine(p5.ObtenerImporteFinal(ws));
            Console.WriteLine();

            //Problema 6//

            Problema6 p6 = new Problema6();
            Console.WriteLine("Problema 6:");
            Console.WriteLine(p6.NormalizarCodigoProducto(" abs 12 e      "));
            Console.WriteLine(p6.NormalizarCodigoProducto("siw 4444     "));
            Console.WriteLine(p6.NormalizarCodigoProducto(null));
            Console.WriteLine();
        }
    }
}

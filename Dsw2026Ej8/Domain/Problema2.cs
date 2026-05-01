using System.Numerics;
using System.Security.Permissions;
namespace dsw2026ej8
{
public class Problema2
  {
    
    public string CrearResumenVenta(long productCode,string productDescription,int quantity,decimal unitPrice)
    {
      var Venta = new {code = productCode, description = productDescription,localQuantity= quantity,total = quantity*unitPrice };

      long code = Venta.code;
      string description = Venta.description;
      int localQuantity = Venta.localQuantity;
      decimal total = Venta.total;
      if(localQuantity<=0) total = 0;
      return $"{code}-{description}-{total}";
                
    }
  }
}
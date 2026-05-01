using System.Dynamic;
using System.Security.Cryptography;

namespace Dsw2026Ej8
{
public abstract class Sale
  {
    private decimal _importe;
    public decimal GetImporte() => _importe;
    public void SetImporte(decimal importe) => _importe = importe;
    public virtual decimal CalculateTotal()
    {
      return 0;
    }
  }
public class RetailSale : Sale
  {
    public override decimal CalculateTotal() => GetImporte();
  }
public class WholesaleSale : Sale
  {
    public override decimal CalculateTotal() => GetImporte()*0.90m;
  }
public class Problema5 : Sale
  {
    public decimal ObtenerImporteFinal(Sale sale) => sale.CalculateTotal();
  }
}
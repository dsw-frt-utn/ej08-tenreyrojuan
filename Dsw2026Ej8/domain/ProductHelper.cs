using System.Diagnostics.Contracts;

namespace Dsw2026Ej8
{
  public partial class ProductHelper
  {
    private long _code;
    private string _description = string.Empty;
    private decimal _price;

    public long GetCode() => _code;
    public string GetDescription() => _description;
    public decimal GetPrice() => _price;
    public void SetCode(long code) => _code = code;
    public void SetDescription(string description) => _description = description;
    public void SetPrice(decimal price) => _price = price;
  }
}
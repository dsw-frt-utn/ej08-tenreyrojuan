using System.Dynamic;

namespace Dsw2026Ej8
{
public class Product
  {
    private string _description = string.Empty;
    public string GetDescription() => _description; 
    public void SetDescription(string description) => _description = description;
    public void ModifyDescription() => _description = "OtraDescripcion"; 
    
  }
public class Problema3
{
  public string CompararCopias(int originalValue, Product product)
    {
      int value = originalValue;
      value++;
      Product p = product;
      p.ModifyDescription();
      return $"{originalValue}-{value}-{p.GetDescription()}";
    }
}
}
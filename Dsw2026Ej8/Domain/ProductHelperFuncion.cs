namespace Dsw2026Ej8
{
public partial class ProductHelper{
    public string ObtenerEtiquetaProducto(long code,string description, decimal price)
    {
        SetCode(code);
        SetDescription(description);
        SetPrice(price);
        return $"[{_code}] {_description} - {_price:C2}";
    }
}
}

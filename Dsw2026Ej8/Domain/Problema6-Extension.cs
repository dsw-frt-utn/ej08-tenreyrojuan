using System.Text;

namespace Dsw2026Ej8
{
  public static class Extentions
  {
    public static string? ToProductCode(this string? code)
    {
      if(code == null) return "SIN-CODIGO";
      string eliminarEspacios = code.Trim();
      string convertirAMayuscula = eliminarEspacios.ToUpper();
      string reemplazarConGuiones = convertirAMayuscula.Replace(" ","-");
      return reemplazarConGuiones;
    }
  } 
}
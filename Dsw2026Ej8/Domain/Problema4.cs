namespace Dsw2026Ej8
{
public class Problema4
  {
    public double? CalcularPromedio(int? nota1,int? nota2,int? nota3)
    {
      double? dNota1 = nota1;
      double? dNota2 = nota2;
      double? dNota3 = nota3;
      double? promedio = (dNota1,dNota2,dNota3) switch
      {
        (not null, not null, not null) => (dNota1 + dNota2+ dNota3)/3,
        (not null,not null, null) => (dNota1+ dNota2)/2,
        (not null,null,not null) => (dNota1+ dNota3)/2,
        (null,not null,not null) => (dNota2+ dNota3)/2,        
        (not null,null,null) => dNota1,
        (null,not null,null) => dNota2,
        (null,null,not null) => dNota3,
        (null,null,null) => 0,
      };
      
      if(dNota1<0||dNota1>10) promedio = (dNota2 + dNota3)/2;
      if(dNota2<0||dNota2>10) promedio = (dNota1 + dNota3)/2;
      if(dNota3<0||dNota3>10) promedio = (dNota1 + dNota2)/2;
      if((dNota1<0||dNota1>10) && (dNota2<0 || dNota2>10)) promedio = dNota3;
      if((dNota1<0||dNota1>10) && (dNota3<0 || dNota3>10)) promedio = dNota2;
      if((dNota2<0||dNota2>10) && (dNota3<0 || dNota3>0)) promedio = dNota1;
      if((dNota1<0 || dNota1>10) && (dNota2<0||dNota2>10) && (dNota3<0 || dNota3>0)) promedio = 0.0;
      
      return promedio;
    }
  } 
}
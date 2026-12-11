using System;
using System.Globalization;
public class Exercicio
{
  public string produto1 = "Computador";
  public string produto2 = "Mesa escritorio";
  public byte idade = 30;
  public int codigo = 12345;
  public char genero = 'M';
  public double preco1 = 2100.0;
  public double preco2 = 650.5;

  public double medida = 53.234567;

  
  public void ExibeProdutos()
  {
   Console.WriteLine("Produtos: ");
   Console.WriteLine("{0}, cujo preco é $ {1:F2}", produto1, preco1); 
   Console.WriteLine("{0}, cujo preco é $ {1:F2}", produto2, preco2);
   Console.WriteLine(""); 
   Console.WriteLine("Registro: {0} anos de idade, codigo {1} e genero: {2}", idade, codigo, genero);
   Console.WriteLine();
   Console.WriteLine("Medida com oito casas decimais: {0:F8}", medida);
   Console.WriteLine("Arredondamento (Três casas decimais): {0:F3}", medida);
   Console.WriteLine("Separador invariant culture: "+medida.ToString("F3", CultureInfo.InvariantCulture));
  }


}
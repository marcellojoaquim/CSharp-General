using System;

public class SaidaDados 
{
  

  string nome = "Maria";
  double salario = 300.6789;
  int idade = 32;

  bool liberar;

  // placeholder
  public void Exibir(bool liberar)
  {
    if(liberar)
    {
      Console.WriteLine("{0} tem {1} anos e recebe R${2:F3}",nome, idade, salario);  
    } else
    {
      System.Console.WriteLine("Nada para exibir");
    }
    
  }  

  // Interpolação

  public void ExibirInterpolacao(bool liberar)
  {
    if(liberar)
    {
      Console.WriteLine($"{nome} tem {idade} anos e recebe R${salario:F2}");
    } else
    {
      Console.WriteLine("Nada para exibir");
    }
  }
}
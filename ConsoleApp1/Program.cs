using System;

namespace ConsoleApp1
{
  internal class Program
  {
    static void Main(string[] args)
    {
      bool entrada;
      string frase, a = " ", b = " ", c = " ", x, y, z, temp;

      Numbers numbers = new Numbers();
      SaidaDados saidaDados = new SaidaDados();
      Exercicio exercicio = new Exercicio();


      Console.Write("Digite: ");
      frase = Console.ReadLine();
      x = Console.ReadLine();
      y = Console.ReadLine();
      z = Console.ReadLine();
      temp = Console.ReadLine();

      //Console.WriteLine("Hello Antigo.");
      //numbers.Escreve();
      //saidaDados.Exibir(false);
      
      /*if(v == "true")
      {
        entrada = true;
      } else
      {
        entrada = false;
      }*/

      //saidaDados.ExibirInterpolacao(entrada);
      //exercicio.ExibeProdutos();

      string[] palavras = temp.Split(' ');

      a = palavras[0];
      b = palavras[1];
      c = palavras[2];

      Console.WriteLine("Você digitou");
      Console.WriteLine(frase);
      Console.WriteLine(x);
      Console.WriteLine(y);
      Console.WriteLine(z);

      foreach (var item in palavras)
      {
        Console.WriteLine(item);
      }
/*
      Console.WriteLine(a);
      Console.WriteLine(b);
      Console.WriteLine(c);
*/
    }
  }
}
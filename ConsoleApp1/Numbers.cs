using System;
using System.Data.Common;
using System.Globalization;

namespace ConsoleApp1
{
  public class Numbers
  {
    int a = 10;
    int b = 11;

    byte c = 127;
    long d = 123456L;

    bool v = true;

    char e = 'A';
    char f = '\u0041';
    
    float fl = 4.5f;

    string nome = "Teste String";

    double bd = 5.321456;

    public void Escreve()
    {
      Console.WriteLine("Inteiros somados "+a+b);
      Console.WriteLine("byte "+c);
      Console.WriteLine("long "+d);
      Console.WriteLine("bool "+v);
      Console.WriteLine("Caracter "+e);
      Console.WriteLine("Caracter Unicode "+f);
      Console.WriteLine("float "+fl);
      Console.WriteLine("string "+nome);
      Console.WriteLine("double "+bd.ToString("F2"));
      Console.WriteLine("double "+bd.ToString("F2", CultureInfo.InvariantCulture));
    }
  }  
}
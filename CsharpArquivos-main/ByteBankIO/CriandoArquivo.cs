using System;
using System.Text;

namespace ByteBankIO;

partial class Program
{

  static void CriandoArquivo()
  {
    var caminhoNovoArquivo = "../ContasExportadas.csv";

    using (var fluxoArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
    {
      var contaComoString = "234,4020,2822.52,Debora";
      var encoding = Encoding.UTF8;

      var buffer = encoding.GetBytes(contaComoString);

      fluxoArquivo.Write(buffer, 0, buffer.Length);

    }
  }

  static void CriarArquivoComWriter(string value)
  {
    var caminhoNovoArquivo = "../ContasExportadas.csv";

    using (var fluxoArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
    using (var escritor = new StreamWriter(fluxoArquivo))
    {
      escritor.Write(value);
    }
  }

  static void TestarEscrita(string value)
  {
    var caminhoNovoArquivo = "../teste.txt";

    using (var fluxoArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
    using (var escritor = new StreamWriter(fluxoArquivo))
    {
      for (int i = 0; i < 1000000; i++)
      {
        escritor.WriteLine(value + $"{i}");
        escritor.Flush(); //despeja o buffer no stream
        Console.WriteLine($"{i}");
        Console.ReadLine();
      }
    }
  }

}

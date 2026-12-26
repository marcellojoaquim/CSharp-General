using System;

namespace ByteBankIO;

partial class Program
{
  static void EscritaBinaria()
  {

    var caminhoNovoArquivo = "../escritaBinaria.txt";

    using (var fluxoArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
    using (var escritor = new BinaryWriter(fluxoArquivo))
    {
      escritor.Write(true);
      escritor.Write(false);
      escritor.Write(454545454545);
    }

    Console.WriteLine("fim");
    Console.ReadKey();
  }

  static void LeituraBinaria(string caminhoArquivo)
  {
    using (var fluxoArquivo = new FileStream(caminhoArquivo, FileMode.Open))
    using (var leitor = new BinaryReader(fluxoArquivo))
    {
      var verdadeiro = leitor.ReadBoolean();
      var falso = leitor.ReadBoolean();
      var inteiro = leitor.ReadInt32();

      System.Console.WriteLine(verdadeiro);
      System.Console.WriteLine(falso);
      System.Console.WriteLine(inteiro);
    }
  }
}

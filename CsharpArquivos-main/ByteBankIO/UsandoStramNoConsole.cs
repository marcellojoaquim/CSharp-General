using System;

namespace ByteBankIO;

partial class Program
{
  static void UsandoStramNoConsole()
  {

    using (var fluxoDados = Console.OpenStandardInput())
    using (var fs = new FileStream("../consoleStream.txt", FileMode.Create))
    {
      var buffer = new byte[1024];

      while (true)
      {
        var bytesLidos = fluxoDados.Read(buffer, 0, 1024);
        fs.Write(buffer, 0, bytesLidos);
        fs.Flush();
        Console.WriteLine($"Bytes lidos no console: {bytesLidos}");
      }
    }

  }
}

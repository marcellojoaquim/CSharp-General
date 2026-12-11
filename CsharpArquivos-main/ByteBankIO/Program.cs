using System.Text;
using ByteBankIO;

class Program
{
    static void Main(string[] args)
    {
        string enderecoArquivo = "../contas.txt";
        int numeroDeBytes = -1;
        var fluxoArquivo = new FileStream(enderecoArquivo, FileMode.Open);
        var buffer = new byte[1024];

        numeroDeBytes = fluxoArquivo.Read(buffer, 0, 1024);

        while (numeroDeBytes > 0)
        {
            numeroDeBytes = fluxoArquivo.Read(buffer, 0, 1024);
            FromByteToString(buffer);
        }

        //FromByteToString(buffer);

        fluxoArquivo.Dispose();

        Console.ReadLine();
    }

    static void EscreverBuffer(byte[] buffer)
    {

        foreach (var b in buffer)
        {
            Console.Write(b.ToString());
            Console.Write(" ");
        }
    }

    static void FromByteToString(byte[] buffer)
    {
        var utf8 = new UTF8Encoding();

        var txt = utf8.GetString(buffer);
        Console.WriteLine(txt);
    }
}
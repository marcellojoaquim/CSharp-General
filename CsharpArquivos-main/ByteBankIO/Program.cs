using ByteBankIO;

class Program
{
    static void Main(string[] args)
    {
        string enderecoArquivo = "../contas.txt";

        var fluxoArquivo = new FileStream(enderecoArquivo, FileMode.Open);

        var buffer = new byte[1024];
        fluxoArquivo.Read(buffer, 0, 1024);

        fluxoArquivo.Dispose();

        Console.ReadLine();
    }
}
using System.Text;
using ByteBankIO;

partial class Program
{
    static void Main(string[] args)
    {
        var enderecoArquivo = "../contas.txt";

        using (var fluxoArquivo = new FileStream(enderecoArquivo, FileMode.Open))
        {
            var leitor = new StreamReader(fluxoArquivo);

            // var linha = leitor.ReadLine();

            // var texto = leitor.ReadToEnd();

            // var num = leitor.Read();

            System.Console.WriteLine("===========Leitura do arquivo via EndOfStream ============");
            while (!leitor.EndOfStream)
            {
                var linha = leitor.ReadLine();
                System.Console.WriteLine(linha);
            }

            // System.Console.WriteLine("===========Leitura de linha============");
            // System.Console.WriteLine(linha);

            // System.Console.WriteLine("============Leitura de texto completo==========");
            // System.Console.WriteLine(texto);

            // System.Console.WriteLine("============Leitura do primeiro byte==========");
            // System.Console.WriteLine(num);
        }
        Console.ReadLine();
    }
}
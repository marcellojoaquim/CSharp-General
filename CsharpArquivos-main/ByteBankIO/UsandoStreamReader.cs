using System.Text;
using ByteBankIO;

partial class Program
{
    static void UsandoStreamReader(string[] args)
    {
        var enderecoArquivo = "../contas.txt";
        List<ContaCorrente> contas = new List<ContaCorrente>();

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

                if (linha != null)
                {
                    contas.Add(ConverterStringParaContaCorrente(linha));
                }

                //System.Console.WriteLine(linha);
            }


            // System.Console.WriteLine("===========Leitura de linha============");
            // System.Console.WriteLine(linha);

            // System.Console.WriteLine("============Leitura de texto completo==========");
            // System.Console.WriteLine(texto);

            // System.Console.WriteLine("============Leitura do primeiro byte==========");
            // System.Console.WriteLine(num);
        }
        Console.ReadLine();
        foreach (ContaCorrente c in contas)
        {
            System.Console.WriteLine(c.ToString());
        }
    }

    static ContaCorrente ConverterStringParaContaCorrente(string linha)
    {
        var cliente = new Cliente();
        string[] campos = linha.Split(',');

        int agencia = int.Parse(campos[0]);
        int numero = int.Parse(campos[1]);

        if (campos[3] != null)
        {
            cliente.Nome = campos[3];
        }
        else
        {
            throw new NullReferenceException("Client can't be null");
        }

        var result = new ContaCorrente(agencia, numero);

        result.Depositar(double.Parse(campos[2].Replace('.', ',')));
        result.Titular = cliente;

        return result;
    }
}
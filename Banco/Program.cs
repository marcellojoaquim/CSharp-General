using System.Globalization;
using System.Linq.Expressions;

namespace Banco;

class Program
{
    static void Main(string[] args)
    {
        Conta c = new Conta();

        Console.WriteLine("Entre com o número da conta: ");
        var conta = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Entre com o titular da conta: ");
        var titular = Console.ReadLine()!;

        Console.WriteLine("Haverá deposito inicial?");
        var depositoInicial = Console.ReadLine();

        switch (depositoInicial)
        {
            case "s":
                Console.WriteLine("Entre com o valor: ");
                double saldo = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

                c = new Conta(titular, conta, saldo);
                break;
            case "n":
                c = new Conta(titular, conta);
                break;
        }

        Console.WriteLine("Dados da conta:");
        Console.WriteLine(c.ToString());

        Console.Write("Entre com o valor para depósito: ");
        var deposito = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

        c.Deposito(deposito);

        Console.WriteLine("Dados da conta atualizados: ");
        Console.WriteLine(c.ToString());

        Console.Write("Entre com o valor para saque: ");
        var saque = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

        c.Saque(saque);
        Console.WriteLine("Dados da conta atualizados: ");
        Console.WriteLine(c.ToString());
    }
}

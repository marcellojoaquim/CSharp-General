using ByteBank.Contas;
using ByteBank.Titular;

namespace ByteBank;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== BEM-VINDO AO BYTEBANK ===\n");

        // 1. Criação dos dois clientes
        Cliente cliente1 = new Cliente("Marcello Silva", "123.456.789-00", "Desenvolvedor .NET");
        Cliente cliente2 = new Cliente("Ana Costa", "987.654.321-11", "Designer");

        // 2. Instanciação das contas (cada conta inicia com saldo padrão de 10)
        ContaCorrente conta1 = new ContaCorrente(1001, "001-A", cliente1);
        ContaCorrente conta2 = new ContaCorrente(1001, "002-B", cliente2);

        Console.WriteLine("--- Estado Inicial das Contas ---");
        Console.WriteLine(conta1);
        Console.WriteLine(conta2);
        Console.WriteLine();

        // 3. A primeira conta recebe um depósito de 450
        Console.WriteLine("--> Realizando depósito de R$ 450,00 na Conta 1...");
        conta1.Depositar(conta1.Conta, 450.00);

        Console.WriteLine($"Novo saldo da Conta 1 (Marcello): R$ {conta1.GetSaldo()}");
        Console.WriteLine();

        Console.WriteLine("--> Transferindo R$ 90,00 da Conta 1 para a Conta 2...");

        double saldoRestante = conta1.Transferir(conta1.Conta, conta2, 90.00);

        Console.WriteLine();

        // 5. Exibição do estado final das contas
        Console.WriteLine("--- Estado Final das Contas ---");
        Console.WriteLine(conta1);
        Console.WriteLine(conta2);
        Console.WriteLine(ContaCorrente.TotalDeContasCriadas);
    }
}

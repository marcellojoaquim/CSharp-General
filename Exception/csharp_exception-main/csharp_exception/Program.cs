using csharp_exception;
using csharp_exception.Titular;
using csharp_exception.Contas;
using csharp_exception.Exceptions;


LeitorDeArquivo leitor = new LeitorDeArquivo("arquivo.txt");

try
{
    leitor.LerProximaLinha();
    leitor.Fechar();
}
catch (FileNotFoundException ex)
{
    System.Console.WriteLine("Arquivo não encontrado.");
}
catch (IOException ex)
{
    System.Console.WriteLine("Leitura de arquivo interrompida.");
}
finally
{
    leitor.Fechar();
}

/*
try
{
    ContaCorrente conta1 = new ContaCorrente(10, "");
}
catch(ArgumentException ex)
{
    Console.WriteLine("Parâmetro com erro " + ex.ParamName);
    Console.WriteLine("Não é possível criar uma conta com o número de agência menor ou igual a zero!");
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.ParamName);
    Console.WriteLine("");
    Console.WriteLine(ex.StackTrace);
    
}
catch (SaldoInsuficienteException ex)
{
    System.Console.WriteLine("Operacao negada, saldo insuficiente.");
    System.Console.WriteLine(ex.Message);
}
*/


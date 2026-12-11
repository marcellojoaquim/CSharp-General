using System.Text;
using bytebank.Modelos.Conta;
using bytebank_ATENDIMENTO.bytebank.Exceptions;

#nullable disable
namespace bytebank_ATENDIMENTO.bytebank.Atendimento;

public class ByteBankAtendimento
{

  private List<ContaCorrente> _listaDeContas = new List<ContaCorrente>();

  private List<ContaCorrente> _listaDeContas2 = new List<ContaCorrente>()
{
    new ContaCorrente(874, 5679787),
    new ContaCorrente(874, 4456668),
    new ContaCorrente(874, 7781438)
};

  private List<ContaCorrente> _listaDeContas3 = new List<ContaCorrente>()
{
    new ContaCorrente(951, 5679787),
    new ContaCorrente(321, 4456668),
    new ContaCorrente(719, 7781438)
};

  public ByteBankAtendimento()
  {
    _listaDeContas2.AddRange(_listaDeContas3);

    _listaDeContas.AddRange(_listaDeContas2);

    for (int i = 0; i < _listaDeContas.Count; i++)
    {
      string _cpf = GerarStringAleatoria(11);
      string _nome = GerarStringAleatoria(20);
      string _profissao = GerarStringAleatoria(15);
      Cliente cliente = new Cliente(_nome, _cpf, _profissao);

      _listaDeContas[i].Titular = cliente;

    }
  }

  public void AtendimentoCliente()
  {

    try
    {
      char opcao = '0';
      while (opcao != '6')
      {
        Console.Clear();
        Console.WriteLine("===============================");
        Console.WriteLine("===       Atendimento       ===");
        Console.WriteLine("===1 - Cadastrar Conta      ===");
        Console.WriteLine("===2 - Listar Contas        ===");
        Console.WriteLine("===3 - Remover Conta        ===");
        Console.WriteLine("===4 - Ordenar Contas       ===");
        Console.WriteLine("===5 - Pesquisar Conta      ===");
        Console.WriteLine("===6 - Sair do Sistema      ===");
        Console.WriteLine("===============================");
        Console.WriteLine("\n\n");
        Console.Write("Digite a opção desejada: ");

        try
        {
          opcao = Console.ReadLine()[0];
        }
        catch (Exception e)
        {

          throw new ByteBankException(e.Message);
        }

        switch (opcao)
        {
          case '1':
            CadastrarConta();
            break;
          case '2':
            ListarContas();
            break;
          case '3':
            RemoverConta();
            break;
          case '4':
            OrdenarContas();
            break;
          case '5':
            PesquisarConta();
            break;
          case '6':
            EncerrarAplicacao();
            break;
          default:
            Console.WriteLine("Opcao não implementada.");
            break;
        }
      }

    }
    catch (ByteBankException e)
    {
      Console.WriteLine($"{e.Message}");
    }
  }

  private void EncerrarAplicacao()
  {
    Console.WriteLine("... Aplicacao encerrada.");
    Console.ReadKey();
  }

  private void CadastrarConta()
  {
    Console.Clear();
    Console.WriteLine("===============================");
    Console.WriteLine("===   CADASTRO DE CONTAS    ===");
    Console.WriteLine("===============================");
    Console.WriteLine("\n");
    Console.WriteLine("=== Informe dados da conta ===");

    Console.Write("Número da Agência: ");
    int numeroAgencia = int.Parse(Console.ReadLine());

    ContaCorrente conta = new ContaCorrente(numeroAgencia);

    Console.Write("Informe o saldo inicial: ");
    conta.Saldo = double.Parse(Console.ReadLine());

    Console.Write("Infome nome do Titular: ");
    conta.Titular.Nome = Console.ReadLine();

    Console.Write("Infome CPF do Titular: ");
    conta.Titular.Cpf = Console.ReadLine();

    Console.Write("Infome Profissão do Titular: ");
    conta.Titular.Profissao = Console.ReadLine();

    _listaDeContas.Add(conta);
    Console.WriteLine("... Conta cadastrada com sucesso! ...");
    Console.ReadKey();
  }

  private void ListarContas()
  {
    Console.Clear();
    Console.WriteLine("===============================");
    Console.WriteLine("===     LISTA DE CONTAS     ===");
    Console.WriteLine("===============================");
    Console.WriteLine("\n");
    if (_listaDeContas.Count <= 0)
    {
      Console.WriteLine("... Não há contas cadastradas! ...");
      Console.ReadKey();
      return;
    }
    foreach (ContaCorrente item in _listaDeContas)
    {
      ImprimirConta(item);
      Console.ReadKey();
    }

  }

  private void RemoverConta()
  {
    Console.Clear();
    Console.WriteLine("===============================");
    Console.WriteLine("===     REMOVENDO CONTA     ===");
    Console.WriteLine("===============================");
    Console.WriteLine("\n");
    Console.WriteLine("=== Informe dados da conta ===");
    Console.Write("Número da conta: ");
    string numeroConta = Console.ReadLine();

    ContaCorrente itemParaRemover = null;

    // Percorre o ArrayList fazendo o cast para o tipo correto (ContaCorrente)
    foreach (var obj in _listaDeContas)
    {
      if (obj is ContaCorrente c && c.Conta == numeroConta)
      {
        itemParaRemover = c;
        break; // Encontrou, pode parar a busca
      }
    }

    if (itemParaRemover != null)
    {
      _listaDeContas.Remove(itemParaRemover);
      Console.WriteLine("Conta removida com sucesso!");
    }
    else
    {
      Console.WriteLine("Conta não encontrada.");
    }
  }

  private void OrdenarContas()
  {
    _listaDeContas.Sort();
    Console.WriteLine("Lista de contas ordenada.");
    Console.ReadKey();
  }

  private void PesquisarConta()
  {
    Console.Clear();
    Console.WriteLine("===============================");
    Console.WriteLine("===     PESQUISAR CONTA     ===");
    Console.WriteLine("===============================");
    Console.WriteLine("\n");
    Console.WriteLine("Deseja pesquisar por (1) NUMERO DA CONTA ou (2) CPF TITULAR ou (3) NUMERO AGENCIA ?");

    switch (int.Parse(Console.ReadLine()))
    {
      case (1):
        Console.WriteLine("Informe o numero da conta: ");
        string _numeroDaConta = Console.ReadLine();
        ContaCorrente consultaConta = ConsultaPorNumeroConta(_numeroDaConta);
        ImprimirConta(consultaConta);
        Console.ReadKey();
        break;

      case (2):
        Console.WriteLine("Informe o cpf: ");
        string _cpf = Console.ReadLine();
        ContaCorrente consultaCpf = ConsultaPorCpfTitular(_cpf);
        ImprimirConta(consultaCpf);
        Console.ReadKey();
        break;
      case (3):
        Console.WriteLine("Informe a agencia: ");
        int _numeroAgencia = int.Parse(Console.ReadLine());
        var listaDeContas = ConsultaPorNumeroAgencia(_numeroAgencia);
        ImprimirLista(listaDeContas);
        Console.ReadKey();
        break;

      default:
        Console.WriteLine("Opção não implementada");
        break;
    }
  }

  private ContaCorrente ConsultaPorCpfTitular(string? cpf)
  {
    // ContaCorrente conta = null;
    // for (int i = 0; i < _listaDeContas.Count; i++)
    // {
    //   if (_listaDeContas[i].Titular.Cpf.Equals(cpf))
    //   {
    //     conta = _listaDeContas[i];
    //     return conta;
    //   }
    // }
    // throw new Exception("Conta não encontrada.");
    var conta = _listaDeContas.Where(c => c.Titular.Cpf == cpf).FirstOrDefault();
    if (conta != null)
    {
      return conta;
    }
    throw new Exception($"Nao encontrado para o parâmetro: {cpf}");
  }

  private ContaCorrente ConsultaPorNumeroConta(string? numeroDaConta)
  {
    //ContaCorrente conta = null;
    // for (int i = 0; i < _listaDeContas.Count; i++)
    // {
    //   if (_listaDeContas[i].Conta.Equals(numeroDaConta))
    //   {
    //     conta = _listaDeContas[i];
    //     return conta;
    //   }
    // }
    var conta = _listaDeContas.Where(c => c.Conta == numeroDaConta).FirstOrDefault();
    if (conta != null)
    {
      return conta;
    }
    throw new Exception($"Nao encontrado para o parâmetro: {numeroDaConta}");
  }

  private List<ContaCorrente> ConsultaPorNumeroAgencia(int numeroAgencia)
  {
    var list = (
      from conta in _listaDeContas
      where conta.NumeroAgencia.Equals(numeroAgencia)
      select conta
      ).ToList();

    if (list != null)
    {
      return list;
    }
    throw new Exception("Não encontrado");
  }

  private static string GerarStringAleatoria(int tamanho)
  {
    const string caracteresPermitidos = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    var stringBuilder = new StringBuilder(tamanho);

    for (int i = 0; i < tamanho; i++)
    {
      int indiceSorteado = Random.Shared.Next(caracteresPermitidos.Length);

      stringBuilder.Append(caracteresPermitidos[indiceSorteado]);
    }

    return stringBuilder.ToString();
  }

  private void ImprimirLista(List<ContaCorrente> list)
  {
    if (list == null)
    {
      throw new Exception("lista vazia");
    }
    foreach (var c in list)
    {
      Console.WriteLine(c.ToString());
    }
  }

  private void ImprimirConta(ContaCorrente item)
  {
    Console.WriteLine("===  Dados da Conta  ===");
    Console.WriteLine("Número da Conta : " + item.Conta);
    Console.WriteLine("Saldo da Conta : " + item.Saldo);
    Console.WriteLine("Titular da Conta: " + item.Titular.Nome);
    Console.WriteLine("CPF do Titular  : " + item.Titular.Cpf);
    Console.WriteLine("Profissão do Titular: " + item.Titular.Profissao);
    Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
  }
}

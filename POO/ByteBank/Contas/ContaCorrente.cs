using ByteBank.Titular;

namespace ByteBank.Contas;

public class ContaCorrente
{

  public static int TotalDeContasCriadas {get; private set;}

  private int numero_agencia;

  public int Numero_Agencia {
    get{return this.numero_agencia;}
    set {
      if(value > 0)
        this.numero_agencia = value;
        }
    }

  private string conta;

  public string? Conta {get; set;}
  private double saldo;
  public Cliente Titular {get; set;}

  public ContaCorrente(int numero_agencia, string numero_conta)
  {
    this.Numero_Agencia = numero_agencia;
    this.Conta = numero_conta;
    TotalDeContasCriadas++;
  }

  public ContaCorrente(int numero_agencia, string numero_conta, double saldo)
  {
    this.Numero_Agencia = numero_agencia;
    this.Conta = numero_conta;
    this.saldo = saldo;
    TotalDeContasCriadas++;
  }

  public ContaCorrente( int numero_agencia, string numero_conta, Cliente cliente): this (numero_agencia, numero_conta)
  {
    this.Titular = cliente;
  }

  public void Depositar(string conta, double valor)
  {
    if(ContaValida(conta))
      this.saldo += valor;
  }

  public double Sacar(string contaCorrente, double valor)
  {
    if(valor > this.saldo)
    {
      Console.WriteLine("Valor incorreto.");
      return 0;
    }

    if(ContaValida(contaCorrente))
      return this.saldo -= valor;

    return 0;
  }

  public double Transferir(string conta, ContaCorrente destino, double valor)
  {
    if(valor > this.saldo)
    {
      Console.WriteLine("Valor incorreto.");
      return 0;
    }

    if(ContaValida(conta))
    {
      this.saldo -= valor;
      destino.saldo += valor;
      return this.saldo;
    }

    return 0;

  }

  public bool ContaValida(string contaCorrente)
  {
    if(contaCorrente.Equals(this.conta))
    {
      return true;
    } else
    {
      return false;
    }
  }

  public void SetSaldo(double valor)
  {
    if(valor < 0)
    {
      return;
    }
    else
    {
      this.saldo = valor;
    }
  }

  public double GetSaldo()
  {
    return this.saldo;
  }

  public override string ToString()
  {
    return "Agencia: "+this.numero_agencia+
    " Conta: "+this.conta +
    " Saldo: "+this.saldo +
    " Titular: "+ this.Titular.NomeTitular;
  }
}
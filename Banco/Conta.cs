using System;
using System.Dynamic;

namespace Banco;

public class Conta
{

  public double Taxa { get; private set; } = 5.00;
  public string Titular { get; set; } = string.Empty;
  public int NumeroConta { get; private set; }
  public double Saldo { get; private set; }

  public Conta() { }

  public Conta(string titular, int numeroConta)
  {
    Titular = titular;
    NumeroConta = numeroConta;
    Saldo = 0.00;
  }

  public Conta(string titular, int numeroConta, double saldo) : this(titular, numeroConta)
  {
    Deposito(saldo);
  }

  public void Deposito(double deposito)
  {
    if (deposito >= 0)
    {
      Saldo += deposito;
    }
    else
    {
      throw new Exception("Valor inválido.");
    }
  }

  public void Saque(double saque)
  {
    Saldo -= saque + Taxa;
  }

  public override string ToString()
  {
    return "Conta: " + NumeroConta + ", Titular: " + Titular + ", Saldo: " + Saldo.ToString("F2");
  }

}

using System;

namespace csharp_exception.Exceptions;

public class SaldoInsuficienteException : OperacaoFinanceiraException
{
  public SaldoInsuficienteException(string msg) : base (msg)
  {
    
  }
}

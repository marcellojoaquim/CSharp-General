using System;

namespace csharp_exception.Exceptions;

public class OperacaoFinanceiraException : Exception
{
  public OperacaoFinanceiraException(string msg) : base (msg)
  {
    
  }

  public OperacaoFinanceiraException(string msg, Exception innerException) : base(msg, innerException)
  {
    
  }
}

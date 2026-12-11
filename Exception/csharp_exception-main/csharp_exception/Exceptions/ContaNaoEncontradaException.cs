using System;

namespace csharp_exception.Exceptions;

public class ContaNaoEncontradaException : Exception
{
  public ContaNaoEncontradaException(string msg) : base(msg)
  {
    
  }
}

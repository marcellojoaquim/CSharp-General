using System;

#nullable disable
namespace bytebank_ATENDIMENTO.bytebank.Exceptions;

[Serializable]
public class ByteBankException : Exception
{
  public ByteBankException() { }

  public ByteBankException(string message) : base("Ocorreu uma exception -> " + message)
  {

  }

  public ByteBankException(string message, Exception inner) : base(message, inner)
  {

  }

  protected ByteBankException(
    System.Runtime.Serialization.SerializationInfo info,
    System.Runtime.Serialization.StreamingContext context) : base(info, context)
  {

  }

}

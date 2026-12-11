using System;
using ByteBank_ADM.Funcionarios;

namespace ByteBank_ADM.SistemasInterno;

public interface IAutenticavel
{
  public string Senha {get; set;}
  public string Nome {get; set;}
  public abstract bool Autenticar(string senha);
}

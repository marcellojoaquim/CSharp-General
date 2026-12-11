using System;
using ByteBank_ADM.SistemasInterno;

namespace ByteBank_ADM.Parceria;

public class ParceiroComercial: IAutenticavel
{
  public string Nome { get; set; }
  public string Senha { get; set; }

  public bool Autenticar(string senha)
  {
    return this.Senha == senha;
  }

}

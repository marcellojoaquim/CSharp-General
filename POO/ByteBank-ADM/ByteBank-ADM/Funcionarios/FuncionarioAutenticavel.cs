using System;
using ByteBank_ADM.SistemasInterno;

namespace ByteBank_ADM.Funcionarios;

public abstract class FuncionarioAutenticavel : Funcionario, IAutenticavel
{
  protected FuncionarioAutenticavel(string nome, string cpf, double salario) : base(nome, cpf, salario)
  {
  }

  public string Senha { get; set ; }

  public bool Autenticar(string senha)
  {
    return this.Senha == senha;
  }

}

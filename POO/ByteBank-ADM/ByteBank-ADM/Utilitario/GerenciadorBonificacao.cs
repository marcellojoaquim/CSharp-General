using System;
using ByteBank_ADM.Funcionarios;

namespace ByteBank_ADM.Utilitario;

public class GerenciadorBonificacao
{
  public double TotalDeBonificacao { get; private set; }

  public void Registrar(Funcionario funcionario)
  {
    this.TotalDeBonificacao += funcionario.GetBoneficacao();
  }

}

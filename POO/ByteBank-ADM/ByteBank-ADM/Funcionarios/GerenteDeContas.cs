using System;
using ByteBank_ADM.SistemasInterno;

namespace ByteBank_ADM.Funcionarios;

public class GerenteDeContas: FuncionarioAutenticavel
{

  public GerenteDeContas(string nome, string cpf, double salario, string senha): base(nome, cpf, salario)
  {
    this.Senha = senha;
  }
  public override double GetBoneficacao()
  {
    return this.Salario * 0.25;
  }

  public override void AumentarSalario()
  {
    this.Salario *= 1.05;
  }

  public override double PremioSemestral()
  {
    throw new NotImplementedException();
  }

}

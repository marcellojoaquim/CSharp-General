using System;

namespace ByteBank_ADM.Funcionarios;

public class Designer: Funcionario
{

  public Designer(string nome, string cpf, double salario): base(nome, cpf, salario)
  {
    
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
    return Salario + Salario * 0.5;
  }

}

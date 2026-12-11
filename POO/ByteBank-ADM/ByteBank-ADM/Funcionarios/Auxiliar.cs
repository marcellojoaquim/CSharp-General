using System;

namespace ByteBank_ADM.Funcionarios;

public class Auxiliar: Funcionario
{

  public Auxiliar(string nome, string cpf, double salario): base(nome, cpf, salario)
  {
    
  }

  public override double GetBoneficacao()
  {
    return this.Salario + Salario * 0.4;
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

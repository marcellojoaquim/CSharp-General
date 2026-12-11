using System;
using ByteBank_ADM.SistemasInterno;

namespace ByteBank_ADM.Funcionarios;

public class Diretor: FuncionarioAutenticavel 
{

  public Diretor(string nome, string cpf, string senha): base(nome, cpf, 5000)
  {
    this.Nome = nome;
    this.Senha = senha;
  }

  public override double GetBoneficacao()
  {
    return this.Salario + (Salario * 0.1);
  }

  public override double PremioSemestral()
  {
    return this.Salario + (Salario * 0.25);
  }

  public override void AumentarSalario()
  {
    this.Salario *= 1.15;
  }

}

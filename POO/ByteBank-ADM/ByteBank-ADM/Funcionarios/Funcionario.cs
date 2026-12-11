
namespace ByteBank_ADM.Funcionarios;

public abstract class Funcionario
{
  public string Nome { get; set; }
  public string Cpf { get; private set; }
  public double Salario { get; protected set; }

  public static int TotalDeFuncionarios { get; private set; }
    
  public Funcionario(string nome, string cpf, double salario)
  {
    Nome = nome;
    Cpf = cpf;
    Salario = salario;    
    TotalDeFuncionarios++;
  }

  public abstract double GetBoneficacao();

  public abstract double PremioSemestral();

  public abstract void AumentarSalario();

  ~Funcionario()
  {
    Console.WriteLine($"Liberando recursos do funcionario: {Nome}");
  }

}
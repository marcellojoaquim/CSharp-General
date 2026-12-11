namespace ByteBank.Titular;

public class Cliente
{
  public string  NomeTitular { get; set; }
  public string  Cpf { get; set; }
  public string  Profissao { get; set; }


  public Cliente(string nome, string cpf, string profissao)
  {
    this.NomeTitular = nome;
    this.Cpf = cpf;
    this.Profissao = profissao;
  }


  public override string ToString()
  {
    return "Nome: "+this.NomeTitular+
    " cpf: "+this.Cpf;
  }
}
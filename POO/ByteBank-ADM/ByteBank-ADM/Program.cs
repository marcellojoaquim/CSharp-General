using ByteBank_ADM.Funcionarios;
using ByteBank_ADM.Utilitario;
using ByteBank_ADM.SistemasInterno;
using ByteBank_ADM.Parceria;

namespace ByteBank_ADM;

class Program
{
    static void Main(string[] args)
    {

        ExecucaoEmEscopo();

        GC.Collect();

        GC.WaitForPendingFinalizers();

        GC.Collect();

        Console.WriteLine("------------------ Fim do programa ------------------");
    }

    private static void ExecucaoEmEscopo()
    {

        Designer designer = new Designer("Desiner", "321", 3500.00);
        Diretor diretor = new Diretor("Diretor", "123", "123");
        GerenteDeContas gerenteDeContas = new GerenteDeContas("Gerente Contas", "456", 4000.00, "123");
        Auxiliar auxiliar = new Auxiliar("Auxiliar", "654", 3000.00);
        ParceiroComercial parceiroComercial = new ParceiroComercial();
        parceiroComercial.Senha = "321";
        parceiroComercial.Nome = "Parceiro Comercial";


        #region Teste 01
        // var gerenciador = new GerenciadorBonificacao();
        // var funcionario = new Funcionario("Func 01", "123", 1000.00);
        // var diretor = new Diretor("Diretor", "123");

        // gerenciador.Registrar(funcionario);
        // gerenciador.Registrar(diretor);

        // Console.WriteLine("-------------funcionario--------------");
        // Console.WriteLine(funcionario.Nome);
        // Console.WriteLine(funcionario.Cpf);
        // Console.WriteLine(funcionario.GetBeneficacao());
        // Console.WriteLine(funcionario.PremioSemestral());
        // Console.WriteLine("------Salario funcionario------------");
        // Console.WriteLine(funcionario.Salario);
        // Console.WriteLine("------Aumentar salario funcionario------------");
        // funcionario.AumentarSalario();
        // Console.WriteLine($"Novo salario funcionario: {funcionario.Salario}");
        // Console.WriteLine();
        // Console.WriteLine("-------------Diretor--------------");
        // Console.WriteLine(diretor.Nome);
        // Console.WriteLine(diretor.Cpf);
        // Console.WriteLine(diretor.GetBeneficacao());
        // Console.WriteLine(diretor.PremioSemestral());
        // Console.WriteLine("------Salario diretor------------");
        // Console.WriteLine(diretor.Salario);
        // Console.WriteLine("--------Aumentar salario diretor------------");
        // diretor.AumentarSalario();
        // Console.WriteLine($"Novo salario diretor: {diretor.Salario}");
        // System.Console.WriteLine();
        // System.Console.WriteLine();
        // System.Console.WriteLine("-----------Demais informacoes----------------");
        // Console.WriteLine("Total de Bonificacoes: " + gerenciador.TotalDeBonificacao);
        // Console.WriteLine("Total de Funcionarios: " + Funcionario.TotalDeFuncionarios);

        #endregion

        #region Teste 02

        //CalcularBonificacao();
        UsarSistema();

        void CalcularBonificacao()
        {
            GerenciadorBonificacao gerenciadorBonificacao = new GerenciadorBonificacao();

            gerenciadorBonificacao.Registrar(designer);
            gerenciadorBonificacao.Registrar(diretor);
            gerenciadorBonificacao.Registrar(gerenteDeContas);
            gerenciadorBonificacao.Registrar(auxiliar);

            Console.WriteLine($"Total Bonificacao: {gerenciadorBonificacao.TotalDeBonificacao}");
        }

        void UsarSistema()
        {
            SistemaInterno sistemaInterno = new SistemaInterno();
            sistemaInterno.Logar(gerenteDeContas, "123");
            sistemaInterno.Logar(diretor, "123");
            sistemaInterno.Logar(parceiroComercial, "321");
        }

        #endregion
    }
}

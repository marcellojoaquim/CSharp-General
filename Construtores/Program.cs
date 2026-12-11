using System.Globalization;
using Construtores;

class Program
{
    static void Main(string[] args)
    {
        
        Console.WriteLine("Entre com os dados do produto");

        // Operador de coalescência
        string nome = Console.ReadLine() ?? string.Empty;
        double preco = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
        int quantidade = int.Parse(Console.ReadLine()!);

        Produto p = new Produto(nome, preco, quantidade);

        Console.WriteLine(p.ToString());

        Console.WriteLine("Digite a quantidade de produtos a ser adicionada");
        int qtd = int.Parse(Console.ReadLine() ?? string.Empty);
        p.AdicionarProdutos(qtd);

        Console.WriteLine(p.ToString());

        Console.WriteLine("Digite a quantidade de produtos a ser removida");
        
        // Null-Forgiving Operator (operador de supressão de nulo)
        qtd = int.Parse(Console.ReadLine()!);

        p.RemoverProduto(qtd);

        Console.WriteLine(p.ToString());
        
    }
}
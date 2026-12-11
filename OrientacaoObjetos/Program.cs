using System.Globalization;

namespace OrientacaoObjetos;

class Program
{
    static void Main(string[] args)
    {
        /*         double p, areaX, areaY;
                Triangulo x, y;
                x = new Triangulo();
                y = new Triangulo();

                Console.WriteLine("Entre com as medidas do triângulo X");
                x.A = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                x.B = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                x.C = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                Console.WriteLine("Entre com as medidas do triângulo Y");
                y.A = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                y.B = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                y.C = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                areaX = x.CalculaArea();

                areaY = y.CalculaArea();

                Console.WriteLine("Area do triangulo X "+areaX.ToString("F4", CultureInfo.InvariantCulture));
                Console.WriteLine("Area do triangulo Y "+areaY.ToString("F4", CultureInfo.InvariantCulture));

                if(areaX > areaY)
                {
                    Console.WriteLine("Maior área: "+areaX.ToString("F4", CultureInfo.InvariantCulture));
                } else
                {
                    Console.WriteLine("Maior área: "+areaY.ToString("F4", CultureInfo.InvariantCulture));
                } */

        /* Produto p = new Produto();
        Console.WriteLine("Entre com os dados do produto");

        p.Nome = Console.ReadLine();
        p.Preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        p.Quantidade = int.Parse(Console.ReadLine());

        Console.WriteLine(p.ToString());

        Console.WriteLine("Digite a quantidade de produtos a ser adicionada");
        var qtd = int.Parse(Console.ReadLine());
        p.AdicionarProdutos(qtd);

        Console.WriteLine(p.ToString());

        Console.WriteLine("Digite a quantidade de produtos a ser removida");
        qtd = int.Parse(Console.ReadLine());

        p.RemoverProduto(qtd);

        Console.WriteLine(p.ToString()); */

        /*

        Retangulo r = new Retangulo();
        
        double raio = 3.0;

        r.Altura = double.Parse(Console.ReadLine()!);
        r.Largura = double.Parse(Console.ReadLine()!);

        Console.WriteLine(r.Diagonal().ToString("F4"));
        Console.WriteLine(r.Perimetro().ToString("F4"));
        Console.WriteLine(r.Area().ToString("F4"));

        // Membros staticos

        var volume = Calculadora.Volume(raio);
        var circunferencia = Calculadora.Circunferencia(raio);

        */

        // Vetores

        int y;
        int n = int.Parse(Console.ReadLine());
        double[] vet = new double[n];
        double sum = 0.0, avg = 0.0;


        for (int i = 0; i < n; i++)
        {
            vet[i] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            sum += vet[i];
        }

        avg = sum / n;

        Console.WriteLine(avg.ToString("F2", CultureInfo.InvariantCulture));

        Calculadora.Triple(ref n, out y);
        Console.WriteLine(n);
        Console.WriteLine(y);

    }
}

using System;

namespace Construtores;

public class ProdutoAutoProperty
{

  private string Nome {get; set;}
  public double Preco {get; private set;}
  public int Quantidade {get; private set;}

  public ProdutoAutoProperty() {}
  public ProdutoAutoProperty(string nome, double preco, int quantidade)
  {
    Nome = nome;
    Preco = preco;
    Quantidade = quantidade;
  }

  public ProdutoAutoProperty(string nome, double preco)
  {
    Nome = nome;
    Preco = preco;
    Quantidade = 0;
  }

   public double ValorTotalEmEstoque()
  {
    if (Preco == 0 || Quantidade == 0)
    {
      return 0.00;
    }
    else
    {
      return Preco * Quantidade;
    }

  }

  public void AdicionarProdutos(int Quantidade)
  {
    this.Quantidade += Quantidade;
  }

  public void RemoverProduto(int Quantidade)
  {
    var result = this.Quantidade -= Quantidade;
    if (result < 0)
    {
      this.Quantidade = 0;
    }
  }

  public override string ToString()
  {
    return "Produto: " + Nome + ", $ "
    + Preco.ToString("F2")
    + ", " + Quantidade
    + " unidades" + ", Total: "
    + ValorTotalEmEstoque().ToString("F2");
  }

}

namespace OrientacaoObjetos;

public class Produto
{
  public string Nome;
  public double Preco;
  public int Quantidade;

  public double ValorTotalEmEstoque()
  {
    if(Preco == 0 || Quantidade == 0)
    {
      return 0.00;
    } else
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
    if(result < 0)
    {
      Quantidade = 0;
    }
  }

  public override string ToString()
  {
    return "Produto: " + Nome + ", $ " 
    + Preco.ToString("F2") 
    + ", " + Quantidade 
    + " unidades"+", Total: "
    +ValorTotalEmEstoque().ToString("F2");
  }
}
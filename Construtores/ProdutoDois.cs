using System;

namespace Construtores;

public class ProdutoDois
{

  private string _nome;
  public double _preco;
  public int _quantidade;

  public ProdutoDois() {}
  public ProdutoDois(string nome, double preco, int quantidade)
  {
    _nome = nome;
    _preco = preco;
    _quantidade = quantidade;
  }

  public ProdutoDois(string nome, double preco)
  {
    _nome = nome;
    _preco = preco;
    _quantidade = 0;
  }

  /*
  public string GetNome()
  {
    return _nome;
  }

  public double GetPreco()
  {
    return _preco;
  }

  public int GetQuantidade()
  {
    return _quantidade;
  }

  public void SetNome(string nome)
  {
    if(nome != null && nome.Length > 1) _nome = nome;
  }
  */

  public string Nome
  {
    get {return _nome;}
    set
    {
      if(value != null && value.Length > 1) _nome = value;
    }
  }

  public int Quantidade
  {
    get {return _quantidade;}
  }

  public double Preco
  {
    get {return _preco;}
  }

   public double ValorTotalEmEstoque()
  {
    if (_preco == 0 || _quantidade == 0)
    {
      return 0.00;
    }
    else
    {
      return _preco * _quantidade;
    }

  }

  public void AdicionarProdutos(int Quantidade)
  {
    _quantidade += Quantidade;
  }

  public void RemoverProduto(int Quantidade)
  {
    var result = _quantidade -= Quantidade;
    if (result < 0)
    {
      Quantidade = 0;
    }
  }

  public override string ToString()
  {
    return "Produto: " + _nome + ", $ "
    + _preco.ToString("F2")
    + ", " + _quantidade
    + " unidades" + ", Total: "
    + ValorTotalEmEstoque().ToString("F2");
  }

}

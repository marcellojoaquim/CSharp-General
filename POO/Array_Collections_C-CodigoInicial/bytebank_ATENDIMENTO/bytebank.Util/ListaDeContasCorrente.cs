using System;
using bytebank.Modelos.Conta;

namespace bytebank_ATENDIMENTO.Util;

public class ListaDeContasCorrente
{
  private ContaCorrente[] _itens = null;
  private int _proximaPosicao = 0;

  public int Tamanho
  {
    get
    {
      return _proximaPosicao;
    }
  }

  public ListaDeContasCorrente(int tamanhoInicial = 5)
  {
    _itens = new ContaCorrente[tamanhoInicial];
  }

  public void Adicionar(ContaCorrente contaCorrente)
  {
    System.Console.WriteLine($"Add iten on position {_proximaPosicao}");
    VerificarCapacidade(_proximaPosicao + 1);
    _itens[_proximaPosicao] = contaCorrente;
    _proximaPosicao++;
  }

  public ContaCorrente MaiorSaldo()
  {
    ContaCorrente _maiorSaldo = _itens[0];
    for (int i = 0; i < _proximaPosicao; i++)
    {
      if (_itens[i].Saldo > _maiorSaldo.Saldo)
      {
        _maiorSaldo.NumeroAgencia = _itens[i].NumeroAgencia;
        _maiorSaldo.NomeAgencia = _itens[i].NomeAgencia;
        _maiorSaldo.Titular = _itens[i].Titular;
        _maiorSaldo.Saldo = _itens[i].Saldo;
      }
    }
    return _maiorSaldo;
  }

  public void RemoverConta(ContaCorrente conta)
  {
    int indiceItem = -1;
    for (int i = 0; i < _proximaPosicao; i++)
    {
      ContaCorrente contaAtual = _itens[i];
      if (contaAtual == conta)
      {
        indiceItem = i;
        break;
      }
    }

    for (int i = indiceItem; i < _proximaPosicao - 1; i++)
    {
      _itens[i] = _itens[i + 1];
    }
    _proximaPosicao--;
    _itens[_proximaPosicao] = null;
  }

  public void ExibeLista()
  {
    for (int i = 0; i < _itens.Length; i++)
    {
      if (_itens[i] != null)
      {
        var conta = _itens[i];
        Console.WriteLine($" Indice[{i}] = " +
            $"Conta:{conta.Conta} - " +
            $"N° da Agência: {conta.NumeroAgencia}");
      }
    }
  }

  public ContaCorrente RecuperarItemPorIndice(int indice)
  {
    if (indice < 0 || indice >= _proximaPosicao)
    {
      throw new ArgumentOutOfRangeException(nameof(indice));
    }

    return _itens[indice];
  }

  public ContaCorrente this[int indice]
  {
    get
    {
      return RecuperarItemPorIndice(indice);
    }
  }

  private void VerificarCapacidade(int tamanhoNecessario)
  {
    if (_itens.Length >= tamanhoNecessario)
    {
      return;
    }
    System.Console.WriteLine("Aumentando capacidade da lista");
    ContaCorrente[] novoArray = new ContaCorrente[tamanhoNecessario];
    for (int i = 0; i < _itens.Length; i++)
    {
      novoArray[i] = _itens[i];
    }
  }
}

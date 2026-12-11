using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using bytebank.Modelos.Conta;
using bytebank_ATENDIMENTO.bytebank.Atendimento;
using bytebank_ATENDIMENTO.bytebank.Exceptions;
using bytebank_ATENDIMENTO.Util;

Console.WriteLine("Boas Vindas ao ByteBank, Atendimento.");

#region Contas Array

// ContaCorrente contaCorrente = new ContaCorrente(123, 1080.00);
// ContaCorrente contaCorrente2 = new ContaCorrente(122, 256.00);
// ContaCorrente contaCorrente3 = new ContaCorrente(124, 512.00);
// contaCorrente.Conta = "contacorrente";
// contaCorrente2.Conta = "contacorrente2";
// contaCorrente3.Conta = "contacorrente3";

// ListaDeContasCorrente listaDeContasCorrente = new ListaDeContasCorrente(3);
// listaDeContasCorrente.Adicionar(contaCorrente);
// listaDeContasCorrente.Adicionar(contaCorrente2);
// listaDeContasCorrente.Adicionar(contaCorrente3);
// System.Console.WriteLine();
// listaDeContasCorrente.ExibeLista();
// System.Console.WriteLine();
// listaDeContasCorrente.RemoverConta(contaCorrente2);
// System.Console.WriteLine();
// listaDeContasCorrente.ExibeLista();

// System.Console.WriteLine();


// for (int i = 0; i < listaDeContasCorrente.Tamanho; i++)
// {
//   ContaCorrente conta = listaDeContasCorrente[i];
//   System.Console.WriteLine($"Indice: [{i}] = {conta.Conta}/{conta.Numero_agencia}");
// }

#endregion

#region byteBank Atendimento

new ByteBankAtendimento().AtendimentoCliente();


#endregion
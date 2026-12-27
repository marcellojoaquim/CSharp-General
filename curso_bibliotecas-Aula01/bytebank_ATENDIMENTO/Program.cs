using bytebank_ATENDIMENTO.bytebank.Atendimento;
using bytebank_GERADORCHAVEPIX;
Console.WriteLine("Boas Vindas ao ByteBank, Atendimento.");
//new ByteBankAtendimento().AtendimentoCliente();


var list = GeradorPix.GetChavesPix(10);
foreach (string c in list)
{
  Console.WriteLine(c);
}


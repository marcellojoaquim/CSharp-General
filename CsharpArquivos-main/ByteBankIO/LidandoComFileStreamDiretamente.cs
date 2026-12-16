using System.Text;
using ByteBankIO;

partial class Program
{
    static void LidandoComFileStreamDiretamente(string[] args)
    {
        string enderecoArquivo = "../contas.txt";

        using (var fluxoArquivo = new FileStream(enderecoArquivo, FileMode.Open))
        {
            int numeroDeBytes = -1;

            var buffer = new byte[1024];

            numeroDeBytes = fluxoArquivo.Read(buffer, 0, 1024);

            while (numeroDeBytes > 0)
            {
                Console.WriteLine($"======== Bytes lidos: {numeroDeBytes} ================");
                numeroDeBytes = fluxoArquivo.Read(buffer, 0, 1024);
                FromByteToString(buffer, numeroDeBytes);
            }

            //FromByteToString(buffer);

            //fluxoArquivo.Dispose();
            fluxoArquivo.Close();

            Console.ReadLine();
        }


    }

    static void EscreverBuffer(byte[] buffer, int bytesLidos)
    {

        foreach (var b in buffer)
        {
            Console.Write(b.ToString());
            Console.Write(" ");
        }
    }

    static void FromByteToString(byte[] buffer, int bytesLidos)
    {
        var utf8 = new UTF8Encoding();

        var txt = utf8.GetString(buffer, 0, bytesLidos);

        //public virtual string GetString(byte[] bytes, int index, int count);
        Console.WriteLine(txt);
    }
}
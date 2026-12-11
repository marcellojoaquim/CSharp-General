using System.Text;

namespace bytebank.Modelos.Conta
{
	public class ContaCorrente : IComparable<ContaCorrente>
	{
		private int _numero_agencia;

		private string _conta;

		private double saldo;

		public Cliente Titular { get; set; }

		public string NomeAgencia { get; set; }

		public int NumeroAgencia
		{
			get
			{
				return _numero_agencia;
			}
			set
			{
				if (value > 0)
				{
					_numero_agencia = value;
				}
			}
		}

		public string Conta
		{
			get
			{
				return _conta;
			}
			set
			{
				if (value != null)
				{
					_conta = value;
				}
			}
		}

		public double Saldo
		{
			get
			{
				return saldo;
			}
			set
			{
				if (!(value < 0.0))
				{
					saldo = value;
				}
			}
		}

		public static int TotalDeContasCriadas { get; set; }

		public bool Sacar(double valor)
		{
			if (saldo < valor)
			{
				return false;
			}
			if (valor < 0.0)
			{
				return false;
			}
			saldo -= valor;
			return true;
		}

		public void Depositar(double valor)
		{
			if (!(valor < 0.0))
			{
				saldo += valor;
			}
		}

		public bool Transferir(double valor, ContaCorrente destino)
		{
			if (saldo < valor)
			{
				return false;
			}
			if (valor < 0.0)
			{
				return false;
			}
			saldo -= valor;
			destino.saldo += valor;
			return true;
		}

		public ContaCorrente(int numero_agencia)
		{
			NumeroAgencia = numero_agencia;
			Conta = Guid.NewGuid().ToString().Substring(0, 8);
			Titular = new Cliente();
			TotalDeContasCriadas++;
		}

		public ContaCorrente(int numero_agencia, double saldo) : this(numero_agencia)
		{
			Saldo = saldo;
		}

		public override string ToString()
		{

			var stringBuilder = new StringBuilder($" === DADOS DA CONTA === \n");
			stringBuilder.Append($"Numero da Agencia : {this.NumeroAgencia} \n");
			stringBuilder.Append($"Saldo da Conta : {this.Saldo} \n");
			return stringBuilder.ToString();
		}

		public int CompareTo(ContaCorrente? other)
		{
			if (other == null)
			{
				return 1;
			}
			else
			{
				return this.NumeroAgencia.CompareTo(other.NumeroAgencia);
			}
		}
	}

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportaFattureDaSergio
{
    public class vendita
    {
        public int IDOpzione { get; set; }
        public int Quantita { get; set; }
        public float PrezzoRiga { get; set; }
        public float TotaleRiga { get; set; }

    }
    public class fattura
	{
		public string CodiceCliente { get; set; }
		public string Cognome { get; set; }
		public string Nome { get; set; }
		public string Email { get; set; }
		public string Cellulare { get; set; }
		public string Indirizzo { get; set; }
		public string Cap { get; set; }
		public string CittaResidenza { get; set; }
		public string ProvinciaResidenza { get; set; }
		public string StatoResidenza { get; set; }
		public string CodiceFiscale { get; set; }
		public string DataNascita { get; set; }
		public string Sesso { get; set; }
		public string ComuneNascita { get; set; }
		public string StatoNascita { get; set; }
		public string CodiceDestinatario { get; set; }
		public string RiferimentoInternet { get; set; }
		public string IDFattura { get; set; }
		public string NumeroFattura { get; set; }
		public string DataFattura { get; set; }
		public float ImportoPagato { get; set; }
		public int Quantita { get; set; }
		public string Pagamento { get; set; }
		List<vendita> vendite { get; set; }
    
    }
	public class mainFattura
    {
        public string messaggio { get; set; }
        public string codice { get; set; }
        public string dati { get; set; }
        public string servertime { get; set; }
        public string debug { get; set; }

    }

	public class tabellaLI
	{
		public string RagioneSociale { get; set; }
		public string CodiceCliente { get; set; }
		public string Indirizzo { get; set; }
		public string Cap { get; set; }
		public string Localita { get; set; }
		public string Provincia { get; set; }
		public string Stato { get; set; }
		public string CodiceFiscale { get; set; }
		public string PartitaIva { get; set; }

		public int Anno { get; set; }
		public string Numero { get; set; }
		public DateTime Data { get; set; }

		public double Qta { get; set; }
		public double Imponibile { get; set; }
		public double Imposta { get; set; }
		public int PercentualeIva { get; set; }
		public double ImportoIvato { get; set; }
		public double Totale { get; set; }
		public int SaleDocId { get; set; }
		

		public string DescrizioneRiga { get; set; }
		public string CondPagamento { get; set; }
		public string ModelloContabile { get; set; }
		public string ServiceOffset { get; set; }


		public string NaturalPerson { get; set; }
		public string Name { get; set; }
		public string LastName { get; set; }
		public DateTime DateOfBirth { get; set; }
		public string IPACode { get; set; }

	}

}

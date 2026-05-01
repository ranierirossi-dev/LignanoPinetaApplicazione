using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;
using Repository.Incassi;
using Repository.Pacchetti;

namespace Repository.Occupazione
{
    [Serializable()]
    public class Vendita : IEquatable<Vendita>, IComparable<Vendita>
    {
        public enum EnumStatoVendita
        { 
            PreventivoValido,
            PreventivoInScadenzaOggi,
            PreventivoScaduto,
            ParzialmentePagato,
            TotalmentePagato,
            NonDefinito
        }

        public EnumStatoVendita StatoVendita 
        {
            get 
            {

                if (TotaleDaPagare <= 0 && TotaleIncassi > 0) return EnumStatoVendita.TotalmentePagato;
                if (TotaleDaPagare > 0 && TotaleIncassi > 0) return EnumStatoVendita.ParzialmentePagato;

                if (DataScadenzaPreventivo.Subtract(DateTime.Today).TotalDays < 0)
                    return EnumStatoVendita.PreventivoScaduto;

                if (DataScadenzaPreventivo.Subtract(DateTime.Today).TotalDays < 0)
                    return EnumStatoVendita.PreventivoScaduto;

                if (DataScadenzaPreventivo.Subtract(DateTime.Today).TotalDays == 0)
                    return EnumStatoVendita.PreventivoInScadenzaOggi;

                if (DataScadenzaPreventivo.Subtract(DateTime.Today).TotalDays > 0)
                    return EnumStatoVendita.PreventivoValido;



                return EnumStatoVendita.NonDefinito;
            }
                
        }

        public int ID { get; set; }
        //public Contratto Contratto { get; set; }
        public int Anno { get; set; }
        public int ProgressivoAnno { get; set; }
        public TipoVoceDettaglioContratto TipoVoce { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public DateTime DataScadenzaPreventivo { get; set; }
        public PuntoVendita PuntoVendita { get; set; }
        public Operatore OperatoreCassa { get; set; }
        public Repository.Anagrafiche.Nominativo NominativoCliente { get; set; }
        public Convenzione ConvenzioneOperatoreTuristico { get; set; }
        public CanaleDiVendita CanalediVendita { get; set; }
        public bool MezzaGiornata { get; set; }
        public bool Stagionale { get; set; }
        public int IDListino { get; set; }
        public int GGTotaliProdotto { get; set; }
        public decimal TariffaRilevata { get; set; }
        public decimal Sconto { get; set; }
        public int PercSconto { get; set; }
        public Iva AliquotaIva { get; set; }
        public string Annotazioni { get; set; }
        public bool Provvisoria { get; set; }
        public bool TemporaneaInternet { get; set; }
        public DateTime DataProvvisoria { get; set; }
        public DateTime DataOraOperazioneAnnullo { get; set; }
        public bool Chiusa { get; set; }
        public DateTime DataChiusura { get; set; }
        public Operatore OperatoreChiusura { get; set; }
        public DateTime DataOraOperazioneChiusura { get; set; }
        public bool Stornata { get; set; }
        public Operatore OperatoreStorno { get; set; }
        public DateTime DataOraOperazioneStorno { get; set; }

        public bool Da_Fatturare { get; set; }
        public string N_Fattura { get; set; }
        public DateTime D_Fattura { get; set; }

        public decimal ImportoCauzione { get; set; }
        public DateTime DataOraCauzione { get; set; }
        public Operatore OperatoreCauzione { get; set; }
        public DateTime DataOraResoCauzione { get; set; }
        public Operatore OperatoreResoCauzione { get; set; }

        public bool HaCauzioneAttiva
        {
            get { return ImportoCauzione > 0 && DataOraResoCauzione.Year < 1900; }
        }
        public bool CauzioneResa
        {
            get { return ImportoCauzione > 0 && DataOraResoCauzione.Year >= 1900; }
        }


        public List<DettaglioVendita> Dettagli { get; set; }

        public List<Incasso> Incassi { get; set; }

        public string Voucher { get; set; }


        public string GetTestoSupplementi(string posto2, DateTime data)
        {
            string testo = "";

            foreach (DettaglioVendita dettaglio in this.DettagliIsProdotto)
            {
                if (dettaglio.InsegnaPosto2.ToLower() == posto2.ToLower())
                {
                    foreach (DettaglioVendita supplemento in this.DettagliIsAccessorio)
                    {
                        if (supplemento.Pacchetto.VisualizzaSuPianta)
                        {
                            if (supplemento.IDPadre == dettaglio.ID)
                            {
                                if (supplemento.Dal <= data && supplemento.Al >= data)
                                {
                                    testo += supplemento.Pacchetto.Sigla + " ";
                                }
                            }
                        }
                    }
                }
            }

            return testo;
        
        }


        public Vendita()
        {

            TipoVoce = new TipoVoceDettaglioContratto() { ID = 0, Descrizione = "", OccupaPosto = true };
            DataCreazione = DateTime.Now;
            Dal = new DateTime(1899, 12, 31);
            Al = new DateTime(1899, 12, 31);
            PuntoVendita = new PuntoVendita() { ID=0 };
            OperatoreCassa = new Operatore() { ID=0 };
            NominativoCliente = new Nominativo() { ID = 0 };
            ConvenzioneOperatoreTuristico = new Convenzione() { ID = 0 };
            CanalediVendita = new CanaleDiVendita() { ID = 0 };
            AliquotaIva = new Iva();
            Dettagli = new List<DettaglioVendita>();
            Incassi = new List<Incasso>();

            DataOraOperazioneAnnullo = new DateTime(1899, 12, 31);
            DataChiusura = new DateTime(1899, 12, 31);
            OperatoreChiusura = new Operatore() { ID = 0 };
            DataOraOperazioneChiusura = new DateTime(1899, 12, 31);

            OperatoreStorno = new Operatore() { ID = 0 };
            DataOraOperazioneStorno = new DateTime(1899, 12, 31);

            ImportoCauzione = 0;
            DataOraCauzione = new DateTime(1899, 12, 31);
            OperatoreCauzione = new Operatore() { ID = 0 };
            DataOraResoCauzione = new DateTime(1899, 12, 31);
            OperatoreResoCauzione = new Operatore() { ID = 0 };

            Voucher = "";
        }

        /// <summary>
        /// Totale della vendita al lordo degli sconti
        /// </summary>
        public decimal TotaleLordo { get { return Dettagli.Sum(x=> x.ImportoLordo); } }
        /// <summary>
        /// Totale degli sconti di tutte le righe della vendita, senza distinzioni
        /// </summary>
        public decimal TotaleSconti { get { return Dettagli.Sum(x => x.ImportoSconto); } }
        /// <summary>
        /// Totale della vendita al netto degli sconti
        /// </summary>
        public decimal TotaleNetto { get { return TotaleLordo - TotaleSconti; } }
        /// <summary>
        /// Totale degli incassi senza distinzione di tipologia
        /// </summary>
        public decimal TotaleIncassi { get { return Incassi.Sum(x=> x.Importo); } }
        public decimal TotaleAcconti { get { return Incassi.Where(i=>i.TipoIncasso.Descrizione.ToLower()=="acconto").Sum(x => x.Importo); } }
        public decimal TotaleCaparre { get { return Incassi.Where(i => i.TipoIncasso.Descrizione.ToLower() == "caparra").Sum(x => x.Importo); } }
        public decimal TotaleSaldi { get { return Incassi.Where(i => i.TipoIncasso.Descrizione.ToLower() == "saldo").Sum(x => x.Importo); } }
        /// <summary>
        /// Totale Netto - Totale Incassi
        /// </summary>
        public decimal TotaleDaPagare { get { return TotaleNetto - TotaleIncassi; } }


        /// <summary>
        /// Totale della vendita lordo prodotto
        /// </summary>
        public decimal TotaleLordoProdotto { get { return Dettagli.Where(x => x.IsProdotto).Sum(x => x.ImportoLordo); } }
        /// <summary>
        /// Totale della vendita lordo extra
        /// </summary>
        public decimal TotaleLordoExtra { get { return Dettagli.Where(x => x.IsExtra).Sum(x => x.ImportoLordo); } }
        public decimal TotaleLordoAccessori { get { return Dettagli.Where(x => x.IsAccesorio).Sum(x => x.ImportoLordo); } }


        public List<DettaglioVendita> DettagliIsProdotto 
        {
            get
            {
                List<DettaglioVendita> lista = Dettagli.Where(x => x.IsProdotto).ToList();
                lista.ForEach(x => x.Vendita = this);
                List<DettaglioVendita> listaOrdinata = lista.OrderBy(y => y.Dal).ToList();
                return listaOrdinata;
            }
        }

        public List<DettaglioVendita> DettagliIsAccessorio
        {
            get
            {
                List<DettaglioVendita> lista = Dettagli.Where(x => x.IsAccesorio).ToList();
                lista.ForEach(x => x.Vendita = this);
                return lista.OrderBy(y => y.Dal).ToList();
            }
        }

        public List<DettaglioVendita> DettagliIsExtra
        {
            get
            {
                List<DettaglioVendita> lista = Dettagli.Where(x => x.IsExtra).ToList();
                lista.ForEach(x => x.Vendita = this);
                return lista.OrderBy(y => y.Dal).ToList();
            }
        }

        public List<DettaglioVendita> DataSourceDettagli
        {
            get
            {
                List<DettaglioVendita> lista = new List<DettaglioVendita>();
                lista.AddRange(this.DettagliIsProdotto);
                lista.AddRange(this.DettagliIsAccessorio);

                lista = lista.OrderBy(x => x.InsegnaPosto2).OrderBy(y => y.Dal).ToList();

                lista.AddRange(this.DettagliIsExtra);

                return lista;
            }
        }


        /// <summary>
        /// Sequenza disabilitata in modo da poter vendere più ombrelloni per documento, vendere ombrelloni 'a salti' ecc...
        /// </summary>
        public bool SequenzaOccupazioneRispettata
        {
            get
            {

       //         if (DettagliIsProdotto.Count == 0) return false;

       //         if (this.Dal != DettagliIsProdotto.First().Dal) return false;
       //         if (this.Al != DettagliIsProdotto.Last().Al) return false;
       //         for (int i = 0; i < DettagliIsProdotto.Count-1; i++)
    			//{
       //             if (DettagliIsProdotto[i].Al.AddDays(1) != DettagliIsProdotto[i + 1].Dal) return false;
                    
       //         }
                return true;
            }
        }

        /// <summary>
        /// Considero una vendita saldata quando la somma degli incassi UGUALE O SUPERA il valore vendita
        /// </summary>
        public bool Saldata 
        {
            get
            {
                return ((TotaleLordo - TotaleIncassi) <= 0);
            }  
        }

        public decimal Saldo { get { return TotaleLordo - TotaleIncassi; } }

        public int CompareTo(Vendita other)
        {
            return ID.CompareTo(other.ID);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Vendita other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return this.ID == other.ID;
        }

        public override bool Equals(object obj)
        {
            Vendita temp = obj as Vendita;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}

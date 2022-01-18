using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Crud;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Mappa;
using Repository.Pacchetti;

namespace Repository.Occupazione
{
    [Serializable()]
    public class DettaglioVendita: IComparable
    {
         public DettaglioVendita()
        {
            Vendita = new Vendita() { Dettagli = new List<DettaglioVendita>(), Incassi= new List<Incassi.Incasso>() };
            Settore = new Settore() { Zona = new Zona() };
            Pacchetto = new Pacchetto() { Composizione= new List<ComposizionePacchetto>(), Iva = new Iva() };
            Posizione = new Posizione();
            Operatore = new Operatore();
        }
       public int ID { get; set; }
        public Vendita Vendita { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public Pacchetto Pacchetto { get; set; }
        public Settore Settore { get; set; }
        public Posizione Posizione { get; set; }
        public Operatore Operatore { get; set; }

        public string InsegnaPosto { get; set; }
        public string InsegnaPosto2 { get; set; }

        public decimal ImportoLordo { get; set; }
        public bool ImportoLocked { get; set; }
        public decimal ImportoSconto { get; set; }
        public int PercSconto { get; set; }
        public bool ImportoScontoLocked { get; set; }

        /// <summary>
        /// Importo Lordo . importo dello sconto
        /// </summary>
        public decimal ImportoNetto { get { return ImportoLordo - ImportoSconto;  } }
        public int Riga { get; set; }
        public int Colonna { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime DataAnnullamento { get; set; }

        public int RifInternet { get; set; }

        public int CompareTo(object obj)
        {
            if (this.Dal > ((DettaglioVendita)obj).Dal) return 1;
            if (this.Dal == ((DettaglioVendita)obj).Dal) return 0;
            if (this.Dal < ((DettaglioVendita)obj).Dal) return -1;
            return 0;
        }

        public bool IsExtra
        {
            get
            {
                return Pacchetto.IsExtra || Pacchetto.IsPack;
            }
        }

        public bool IsAccesorio 
        {
            get
            {
                return Pacchetto.IsAccessorio;
            }
        }

        public bool IsProdotto
        {
            get
            {
                return Pacchetto.IsProdotto;
            }
        }

        public int IDPadre { get; set; }

        public DettaglioVendita Clone()
        {
            return this.CloneToClass<DettaglioVendita>();
        }

        public override int GetHashCode()
        {
            return this.ID;
        }

        public override bool Equals(object obj)
        {
            DettaglioVendita d = obj as DettaglioVendita;
            if (this.ID == d.ID && this.Dal == d.Dal && this.Al == d.Al && this.ImportoNetto == d.ImportoNetto)
            {
                return true;
            }
            return false;
        }
    }
}

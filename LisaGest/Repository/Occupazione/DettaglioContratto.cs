using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Mappa;
using Repository.Pacchetti;

namespace Repository.Occupazione
{
    public class DettaglioContratto : IEquatable<DettaglioContratto>, IComparable<DettaglioContratto>
    {
        public int ID { get; set; }
        //public Contratto Contratto { get; set; }
        public int Anno { get; set; }
        public int ProgressivoAnno { get; set; }

        public TipoVoceDettaglioContratto TipoVoce { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public int Qta { get; set; }
        public PuntoVendita PuntoVendita { get; set; }
        public Operatore OperatoreCassa { get; set; }
        public Nominativo NominativoCliente { get; set; }
        public Convenzione ConvenzioneOperatoreTuristico { get; set; }
        public CanaleDiVendita CanalediVendita { get; set; }
        public Settore Settore { get; set; }
        public int Riga { get; set; }
        public int Colonna { get; set; }
        public string InsegnaPosto { get; set; }
        public Pacchetto Pacchetto { get; set; }
        public Posizione Posizione { get; set; }
        public IntervalloGiorni Intervallo { get; set; }
        public bool MezzaGiornata { get; set; }
        public decimal TariffaRilevata { get; set; }
        public decimal TariffaManuale { get; set; }
        public decimal Sconto1 { get; set; }
        public decimal Sconto2 { get; set; }
        public decimal TariffaEffettiva { get; set; }
        public Iva AliquotaIva { get; set; }
        public string Annotazioni { get; set; }
        public DettaglioContratto()
        {
            TipoVoce = new TipoVoceDettaglioContratto() { ID = 0, Descrizione = "", OccupaPosto = true };
            DataCreazione = DateTime.Now;
            Dal = new DateTime(1899, 12, 31);
            Al = new DateTime(1899, 12, 31);
            Qta = 1;
            PuntoVendita = new PuntoVendita() { ID=0 };
            OperatoreCassa = new Operatore() { ID=0 };
            NominativoCliente = new Nominativo() { ID = 0 };
            ConvenzioneOperatoreTuristico = new Convenzione() { ID = 0 };
            CanalediVendita = new CanaleDiVendita() { ID = 0 };
            Settore = new Settore();
            InsegnaPosto = "";
            Pacchetto = new Pacchetto();
            Posizione = new Posizione();
            Intervallo = new IntervalloGiorni();
            AliquotaIva = new Iva();
        }

        public int CompareTo(DettaglioContratto other)
        {
            return ID.CompareTo(other.ID);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(DettaglioContratto other)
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
            DettaglioContratto temp = obj as DettaglioContratto;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}

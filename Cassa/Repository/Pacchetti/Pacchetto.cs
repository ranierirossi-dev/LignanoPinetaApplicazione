using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Repository.Pacchetti
{
    [Serializable()]
    public class Pacchetto: IEquatable<Pacchetto>, IComparable<Pacchetto>
    {
        public int ID { get; set; }
        public string Sigla { get; set; }
        public string Descrizione { get; set; }
        public string DescrizioneEstesa { get; set; }
        public bool IsProdotto { get; set; }
        public bool IsAccessorio { get; set; }
        public bool IsExtra { get; set; }
        public bool IsPack { get; set; }
        public bool VisualizzaSuPianta { get; set; }

        public bool RichiediPeriodo { get; set; }
        public int RepartoFiscale { get; set; }
        public Iva Iva { get; set; }
        public List<ComposizionePacchetto> Composizione { get; set; }
        public Color Colore { get; set; }
        public string PerCombo 
        {
            get
            {
                return Sigla + " - " + Descrizione;
            }
            
        }


        public Pacchetto()
        {
            Sigla = "";
            Descrizione = "";
            DescrizioneEstesa = "";
            IsProdotto = false;
            IsAccessorio = false;
            IsExtra = false;
            IsPack = false;
            RichiediPeriodo = true;
            Iva = new Pacchetti.Iva();
            Composizione = new List<ComposizionePacchetto>();
            Colore = Color.White;
        }

        public Pacchetto Clone()
        {
            Type type = this.GetType();
            Pacchetto r = new Pacchetto();
            var props = type.GetProperties();
            foreach (var proprieta in props)
            {
                var a = proprieta.GetValue(this);
                proprieta.SetValue(r, a);
            }
            return r;
        }

        public int CompareTo(Pacchetto other)
        {
            return Sigla.CompareTo(other.Sigla);
        }
        public override int GetHashCode()
        {
            return ID;
        }
        public bool Equals(Pacchetto other)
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
            Pacchetto temp = obj as Pacchetto;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public override string ToString()
        {
            return Sigla + " - " + Descrizione;
        }
    }
}

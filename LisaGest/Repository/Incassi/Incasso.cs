using System;
using System.Linq;
using Repository.Anagrafiche;
using Repository.Mappa;
using Repository.Occupazione;

namespace Repository.Incassi
{
    [Serializable()]
    public class Incasso : IEquatable<Incasso>, IComparable<Incasso>
    {
        public int ID { get; set; }
        public DateTime Data { get; set; }
        public Vendita Vendita { get; set; }
        public TipoIncasso TipoIncasso { get; set; }
        public ModalitaIncasso ModalitaIncasso { get; set; }
        public PuntoVendita PuntoVendita { get; set; }
        public Settore Settore { get; set; }
        public Buono Buono { get; set; }
        public Voucher Voucher { get; set; }
        public Pack Pack { get; set; }
        public string CodiceLotteria { get; set; }
        public decimal Importo { get; set; }
        public decimal DebitoInAperturaPratica { get; set; }
        public decimal DebitoInChiusuraPratica { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public Operatore Operatore { get; set; }
        public string TipoOperazione { get; set; }
        public int PrgGiornata { get; set; }
        public int PrgAnno { get; set; }
        public string Annotazioni { get; set; }


        public Incasso()
        {
            Data = DateTime.Today;
            DataRegistrazione = DateTime.Now;
            Operatore = new Operatore();
            Vendita = new Vendita();
            TipoIncasso = new TipoIncasso();
            TipoOperazione = "";
            ModalitaIncasso = new ModalitaIncasso();
            PuntoVendita = new PuntoVendita();
            Settore = new Settore();
            Buono = new Buono();
            Voucher = new Voucher();
            Pack = new Pack();
            Annotazioni = "";
            CodiceLotteria = "";
        }
        public int CompareTo(Incasso other)
        {
            return Data.CompareTo(other.Data);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Incasso other)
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
            Incasso temp = obj as Incasso;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public Incasso Clone()
        {
            Type type = this.GetType();
            Incasso r = new Incasso();
            var props = type.GetProperties();
            foreach (var prop in props)
            {
                var a = prop.GetValue(this);
                if (prop.CanWrite)
                    prop.SetValue(r, a);
            }
            return r;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Repository.Mappa
{
    [Serializable()]
    public class ElementoGrafico : IEquatable<ElementoGrafico>
    {
        
        public int ID { get; set; }
        public string TipoElemento { get; set; }
        public Settore Settore { get; set; }
        public string Insegna { get; set; }
        public PointF Origine { get; set; }
        public SizeF Dimensioni { get; set; }
        public Color BackGroundColor { get; set; }
        public Color BorderColor { get; set; }
        public string ImageFile { get; set; }

        public ElementoGrafico()
        {
            TipoElemento = "";
            Insegna = "";
            ImageFile = "";
            Settore = new Settore();
            Origine = new PointF();
            Dimensioni = new SizeF();

        }

        public RectangleF Rectangle
        {
            get
            {
                return new RectangleF(Origine, Dimensioni);
            }
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(ElementoGrafico other)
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
            ElementoGrafico temp = obj as ElementoGrafico;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}

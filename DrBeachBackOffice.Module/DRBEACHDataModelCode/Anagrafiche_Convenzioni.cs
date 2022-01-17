using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Drawing;
using DevExpress.ExpressApp.DC;

namespace DrBeachBackOffice.Module.Database
{
    [XafDefaultProperty(nameof(LookUpDescription))]
    public partial class Anagrafiche_Convenzioni
    {
        public Anagrafiche_Convenzioni(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
        public Color ColorePredefinito
        {
            get
            {
                return COLORE == -1 ? Color.Empty : Color.FromArgb(COLORE);
            }
            set
            {
                COLORE = value.IsEmpty ? -1 : value.ToArgb();
            }
        }
        public Color ColoreSeParzialmentePagato
        {
            get
            {
                return COLOREPARZIALMENTEPAGATO == -1 ? Color.Empty : Color.FromArgb(COLOREPARZIALMENTEPAGATO);
            }
            set
            {
                COLOREPARZIALMENTEPAGATO = value.IsEmpty ? -1 : value.ToArgb();
            }
        }
        public Color ColoreSeNonPagato
        {
            get
            {
                return COLORENONPAGATO == -1 ? Color.Empty : Color.FromArgb(COLORENONPAGATO);
            }
            set
            {
                COLORENONPAGATO = value.IsEmpty ? -1 : value.ToArgb();
            }
        }
        public string LookUpDescription
        {
            get
            {
                return $"{INSEGNA} ({RAGSOC1} - {RAGSOC2})";
            }
        }
    }

}

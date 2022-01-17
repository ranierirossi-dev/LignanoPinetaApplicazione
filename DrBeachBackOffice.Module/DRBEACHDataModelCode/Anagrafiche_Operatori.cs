using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.ExpressApp.DC;
using System.Drawing;

namespace DrBeachBackOffice.Module.Database
{
    [XafDefaultProperty(nameof(LookUpDescription))]
    public partial class Anagrafiche_Operatori
    {
        public Anagrafiche_Operatori(Session session) : base(session) { }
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

        public string LookUpDescription
        {
            get
            {
                return $"{NOMINATIVO}".Trim();
            }
        }
    }

}

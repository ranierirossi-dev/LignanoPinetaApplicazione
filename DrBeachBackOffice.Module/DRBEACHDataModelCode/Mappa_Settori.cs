using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.ExpressApp.DC;

namespace DrBeachBackOffice.Module.Database
{
    [XafDefaultProperty(nameof(LookUpDescription))]
    public partial class Mappa_Settori
    {
        public Mappa_Settori(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
        public string LookUpDescription
        {
            get
            {
                string zona = "";
                if (IDZONA != null) zona = IDZONA.DESCRIZIONE;
                return $"{zona} - {DESCRIZIONE}";
            }
        }
    }

}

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
    public partial class Listini_Stagionalita
    {
        public Listini_Stagionalita(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
        public string LookUpDescription
        {
            get
            {
                return $"{DESCRIZIONE}";
            }
        }
    }

}

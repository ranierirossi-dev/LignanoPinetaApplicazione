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
    public partial class Anagrafiche_Nominativi
    {
        public Anagrafiche_Nominativi(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
        public string LookUpDescription
        {
            get
            {
                return $"{COGNOME} {NOME} {EMAIL1} {EMAIL2}".Trim();
            }
        }
    }

}

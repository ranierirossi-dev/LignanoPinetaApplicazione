using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace DrBeachBackOffice.Module.Database
{

    public partial class Mappa_Settori
    {
        public Mappa_Settori(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}

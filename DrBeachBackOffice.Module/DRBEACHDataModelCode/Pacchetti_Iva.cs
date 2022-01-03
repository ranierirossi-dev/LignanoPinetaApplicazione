using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace DrBeachBackOffice.Module.Database
{

    public partial class Pacchetti_Iva
    {
        public Pacchetti_Iva(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}

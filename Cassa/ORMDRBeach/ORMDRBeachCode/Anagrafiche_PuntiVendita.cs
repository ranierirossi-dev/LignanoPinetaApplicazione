using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Cassa.ORMDRBeach.BM_DRBEACH
{

    public partial class Anagrafiche_PuntiVendita
    {
        public Anagrafiche_PuntiVendita(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}

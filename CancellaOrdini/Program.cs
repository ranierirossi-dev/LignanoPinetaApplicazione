using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CancellaOrdini
{
    class Program
    {
        static void Main(string[] args)
        {

            ClasseDatiIstes.ConnessioneSql.Instance().Server = Properties.Settings.Default.SERVER;
            ClasseDatiIstes.ConnessioneSql.Instance().Database = Properties.Settings.Default.DATABASE;
            ClasseDatiIstes.ConnessioneSql.Instance().UserName = Properties.Settings.Default.USER;
            ClasseDatiIstes.ConnessioneSql.Instance().Password = Properties.Settings.Default.PASSWORD;
            ClasseDatiIstes.ConnessioneSql.Instance().GetDatasetFromStored("Internet.CancellaOrdiniAbbandonati");
            Environment.Exit(0);
        }
    }
}

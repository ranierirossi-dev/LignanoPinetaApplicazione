using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PulsantiRT
{
    public partial class RTFunzioniRapide : Form
    {
        public RTFunzioniRapide()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ip = ConfigurationManager.AppSettings["IPRT"];

            XonXoffLibrary.XonXoff.IstesECR istesECR = new XonXoffLibrary.XonXoff.IstesECR
            {
                Server = ip,
                Port = 9100
            };
            istesECR.InviaAdECR("2f");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ip = ConfigurationManager.AppSettings["IPRT"];

            XonXoffLibrary.XonXoff.IstesECR istesECR = new XonXoffLibrary.XonXoff.IstesECR
            {
                Server = ip,
                Port = 9100
            };
            istesECR.InviaAdECR("1F");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string ip = ConfigurationManager.AppSettings["IPRT"];

            XonXoffLibrary.XonXoff.IstesECR istesECR = new XonXoffLibrary.XonXoff.IstesECR
            {
                Server = ip,
                Port = 9100
            };
            istesECR.InviaAdECR("a");

        }
    }
}

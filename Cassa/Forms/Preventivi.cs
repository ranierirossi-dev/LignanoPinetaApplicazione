using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Listini;
using Repository.Pacchetti;

namespace Cassa.Forms
{
    public partial class Preventivi : Form
    {
        private DateTime mDal;
        public DateTime Dal { get { return mDal; } set { mDal = value; Preventivazione(); } }
        private DateTime mAl;
        public DateTime Al { get { return mAl; } set { mAl = value; Preventivazione(); } }


        public bool Stagionale { get; set; }
        
        public Preventivi()
        {
            InitializeComponent();
        }

        private void Preventivi_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

        }
        private void Preventivazione()
        {
            bool pomeriggio = (Dal.Date == DateTime.Today.Date) && Program.PuntoVenditaSelezionato.OrarioMezzaGiornata.TimeOfDay.Subtract(DateTime.Now.TimeOfDay).Seconds < 0;

            try
            {
                Listino listino = Program.ListinoInUso;
                
                List<RigaPreventivo> lista = new List<RigaPreventivo>();

                Dictionary<string, Pacchetto> pacchetti = new Dictionary<string, Pacchetto>();
                pacchetti.Add("LIGHT", Program.ProxyProgramma.Pacchetti.Single(x => x.Sigla == "LIGHT"));
                pacchetti.Add("VIP", Program.ProxyProgramma.Pacchetti.Single(x => x.Sigla == "VIP"));
                pacchetti.Add("ELITE", Program.ProxyProgramma.Pacchetti.Single(x => x.Sigla == "ELITE"));
                Dictionary<string, Posizione> posizioni = new Dictionary<string, Posizione>();

                posizioni.Add("a", Program.ProxyProgramma.Posizioni.Single(x => x.Sigla == "A"));
                posizioni.Add("b", Program.ProxyProgramma.Posizioni.Single(x => x.Sigla == "B"));
                posizioni.Add("c", Program.ProxyProgramma.Posizioni.Single(x => x.Sigla == "C"));
                posizioni.Add("d", Program.ProxyProgramma.Posizioni.Single(x => x.Sigla == "D"));
                posizioni.Add("e", Program.ProxyProgramma.Posizioni.Single(x => x.Sigla == "E"));

                foreach (var posizione in posizioni)
                {
                    lista.Add(new RigaPreventivo()
                    {
                        Posizione = posizione.Value.Descrizione,
                        Oll = Math.Round(Program.ProxyProgramma.GetTariffa(listino, pacchetti["LIGHT"], posizione.Value, Dal.Date, Al.Date), 2),
                        Ols = Math.Round(Program.ProxyProgramma.GetTariffa(listino, pacchetti["VIP"], posizione.Value, Dal.Date, Al.Date), 2),
                        Oss = Math.Round(Program.ProxyProgramma.GetTariffa(listino, pacchetti["ELITE"], posizione.Value, Dal.Date, Al.Date), 2),
                    });
                }

                gridPreventivi.DataSource = lista;
                foreach (DataGridViewColumn item in gridPreventivi.Columns)
                {
                    item.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;    
                }
                
            }
            catch (Exception)
            {

            }

        }
    }
}

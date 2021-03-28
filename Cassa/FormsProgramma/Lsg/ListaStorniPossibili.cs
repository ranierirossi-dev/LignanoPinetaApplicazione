using Repository.Incassi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Occupazione;

namespace Cassa.FormsProgramma.Lsg
{
    public partial class ListaStorniPossibili : Form
    {
        //#region eventi personalizzati
        //public event EventHandler StornoEffettuato;
        //#endregion

        public Vendita VenditaInAtto { get; set; }

        public ListaStorniPossibili()
        {
            InitializeComponent();
        }

        private void ListaStorniPossibili_Load(object sender, EventArgs e)
        {
            lstStorni.ListaNavigazione(StorniPossibili());
        }

        List<Incasso> StorniPossibili()
        {
            if (VenditaInAtto == null) return new List<Incasso>();

            return VenditaInAtto.Incassi.Where(x => x.Data.Date == DateTime.Today.Date).ToList();

        }

        private void btnStorna_Click(object sender, EventArgs e)
        {

            Incasso incassotmp;
            foreach (ListViewItem item in lstStorni.SelectedItems)
            {
                incassotmp = item.Tag as Incasso;
                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "storno", incassotmp.TipoIncasso.Descrizione, -incassotmp.Importo, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "storno", -incassotmp.Importo, VenditaInAtto.Dettagli, -incassotmp.Importo, 0, 0, -incassotmp.Importo);



                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Delete(incassotmp);
                if (incassotmp.TipoOperazione.ToLower() == "supplemento")
                {
                    VenditaInAtto.TariffaRilevata -= incassotmp.Importo;
                    
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);

                    foreach (DettaglioVendita supp in VenditaInAtto.DettagliIsAccessorio)
                    {
                        if (incassotmp.DataRegistrazione.Subtract(supp.DataCreazione).Seconds < 5)
                        {
                            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(supp);

                        }
                    }
                }

            }
            VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);

            if (VenditaInAtto.Incassi.Count == 0)
            {
                if (VenditaInAtto.DataCreazione.Date == DateTime.Today.Date)
                {
                    if (MessageBox.Show("Desideri cancellare definitivamente anche la prenotazione?", "Storno prenotazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                    {
                        Program.ClassePerOccupazione.StornaVendita(VenditaInAtto, Program.OperatoreAttivo);
                        Close();
                        return;
                    }
                }
            }

            lstStorni.ListaNavigazione(StorniPossibili());
        }
    }
}

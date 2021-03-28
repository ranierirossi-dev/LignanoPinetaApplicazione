using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Incassi;
using Repository.Listini;
using DrBeachAdmin.Pacchetti;
using Repository.Pacchetti;
using Repository.Proxy;

namespace DrBeachAdmin.Listini
{
    public partial class AlberoTariffe : Form
    {

        private TreeNode NodoBuoni { get { return tvListini.Nodes["buoni"]; } }

        private TreeNode NodoListini { get { return tvListini.Nodes["listini"]; } }
        private TreeNode NodoPosizioni { get { return tvListini.Nodes["posizioni"]; } }
        private TreeNode NodoIntervalli { get { return tvListini.Nodes["intervallogiorni"]; } }
        private TreeNode NodoStagionalita { get { return tvListini.Nodes["stagionalita"]; } }
        private TreeNode NodoTariffe { get { return tvListini.Nodes["tariffe"]; } }
        private TreeNode NodoManagerPacchetti { get { return tvListini.Nodes["composizionepacchetti"]; } }
        private TreeNode NodoPacchetti { get { return NodoManagerPacchetti.Nodes["pacchetti"]; } }
        private TreeNode NodoMateriale { get { return NodoManagerPacchetti.Nodes["materiale"]; } }
        private TreeNode NodoIva { get { return NodoManagerPacchetti.Nodes["iva"]; } }
        
        public AlberoTariffe()
        {
            InitializeComponent();
        }

        private void AlberoListini_Load(object sender, EventArgs e)
        {
            CaricamentoAlbero();
        }

        void CaricamentoAlbero()
        {
            tvListini.Nodes.Add("listini", "Listini");
            tvListini.Nodes.Add("composizionepacchetti", "Manager Pacchetti");
            tvListini.Nodes.Add("posizioni", "Posizioni");
            tvListini.Nodes.Add("intervallogiorni", "Intervallo Giorni");
            tvListini.Nodes.Add("stagionalita", "Stagionalita");
            tvListini.Nodes.Add("tariffe", "Tariffe");
            tvListini.Nodes.Add("buoni", "Buoni");

            NodoManagerPacchetti.Nodes.Add("iva", "Aliquote Iva");
            NodoManagerPacchetti.Nodes.Add("materiale", "Materiale");
            NodoManagerPacchetti.Nodes.Add("pacchetti", "Pacchetti");


            foreach (Stagionalita item in Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita())
            {
                TreeNode nodoS= NodoStagionalita.Nodes.Add("s:" + item.ID.ToString(), item.Descrizione);
                nodoS.Tag = item;
            }
            foreach (Pacchetto item in Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti())
            {
                TreeNode nodo = NodoPacchetti.Nodes.Add("pp:" + item.ID.ToString(), item.Descrizione);
                nodo.Tag = item;
            }
        }

        void CaricaSottoalberoTariffe()
        {
            NodoTariffe.Nodes.Clear();

            var llistini = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetListini();
            var lpacchetti = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti();
            var lposizioni = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetPosizioni();
            var lstag = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita();
            var linter = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetIntervalloGiorni();

            foreach (Listino listino in llistini)
            {
                TreeNode nodoListino = NodoTariffe.Nodes.Add("tl:" + listino.ID.ToString(), listino.Descrizione);
                nodoListino.Tag = listino;
                foreach (Pacchetto pacchetto in lpacchetti)
                {
                    TreeNode nodoPacchetto = nodoListino.Nodes.Add("tp:" + pacchetto.ID.ToString(), pacchetto.Descrizione);
                    nodoPacchetto.Tag = pacchetto;


                    //foreach (Posizione posizione in lposizioni)
                    //{
                    //    TreeNode nodoPosizione = nodoPacchetto.Nodes.Add(posizione.Descrizione);
                    //    nodoPosizione.Tag = posizione;
                    //    foreach (Stagionalita stagionalita in lstag)
                    //    {
                    //        TreeNode nodoStagionalita = nodoPosizione.Nodes.Add(stagionalita.Descrizione);
                    //        nodoStagionalita.Tag = stagionalita;
                    //        if (!stagionalita.Stagionale)
                    //        {
                    //            foreach (IntervalloGiorni intervallo in linter)
                    //            {
                    //                TreeNode nodoIntervallo = nodoStagionalita.Nodes.Add(intervallo.Descrizione);
                    //                nodoIntervallo.Tag = intervallo;
                    //            }
                    //        }
                    //    }
                    //}

                }
            }
        }

        private void BtnNewClick(object sender, EventArgs e)
        {
            if (tvListini.SelectedNode.Equals(NodoListini))
            {
                NewListino();
            }
            if (tvListini.SelectedNode.Equals(NodoPosizioni))
            {
                NewPosizione();
            }
            if (tvListini.SelectedNode.Equals(NodoIntervalli))
            {
                NewIntervallo();
            }
            if (tvListini.SelectedNode.Equals(NodoStagionalita))
            {
                NewStagionalita();
            }
            if (tvListini.SelectedNode.Name.StartsWith("s:"))
            {
                NewPeriodi();
            }
            if (tvListini.SelectedNode.Equals(NodoMateriale))
            {
                NewMateriale();
            }
            if (tvListini.SelectedNode.Equals(NodoPacchetti))
            {
                NewPacchetto();
            }
            if (tvListini.SelectedNode.Equals(NodoIva))
            {
                NewIva();
            }
            if (tvListini.SelectedNode.Equals(NodoBuoni))
            {
                NewBuono();
            }
            if (tvListini.SelectedNode.Name.StartsWith("pp:"))
            {
                NewComposizione();
            }
        
        }

        #region gestione listini
        private void NewListino()
        {
            SchedaListino frm = new SchedaListino();
            frm.MdiParent = this.MdiParent;
            frm.Listino = new Listino();
            frm.NewListino += FrmNewListino;
            frm.Show();
        }
        void FrmNewListino(object sender, SchedaListino.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Listino);
            if (tvListini.SelectedNode.Equals(NodoListini))
            {
                lvListini.AddNewItem(e.Listino);
            }
        }
        void EditListino(Listino p)
        {
            SchedaListino frm = new SchedaListino();
            frm.MdiParent = this.MdiParent;
            frm.Listino = p;
            frm.UpdListino += FrmUpdListino;
            frm.Show();
        }
        void FrmUpdListino(object sender, SchedaListino.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Listino);
            lvListini.UpdateItem(e.Listino);
        }
        #endregion

        #region gestione posizione
        private void NewPosizione()
        {
            SchedaPosizione frm = new SchedaPosizione();
            frm.MdiParent = this.MdiParent;
            frm.Posizione = new Posizione();
            frm.NewPosizione += FrmNewPosizione;
            frm.Show();
        }
        void FrmNewPosizione(object sender, SchedaPosizione.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Posizione);
            if (tvListini.SelectedNode.Equals(NodoPosizioni))
            {
                lvListini.AddNewItem(e.Posizione);
            }
        }
        void EditPosizione(Posizione p)
        {
            SchedaPosizione frm = new SchedaPosizione();
            frm.MdiParent = this.MdiParent;
            frm.Posizione = p;
            frm.UpdPosizione += FrmUpdPosizione;
            frm.Show();
        }
        void FrmUpdPosizione(object sender, SchedaPosizione.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Posizione);
            lvListini.UpdateItem(e.Posizione);
        }        
        #endregion

        #region gestione Intervallo giorni
        private void NewIntervallo()
        {
            SchedaLunghezzaPeriodo frm = new SchedaLunghezzaPeriodo();
            frm.MdiParent = this.MdiParent;
            frm.Intervallo = new IntervalloGiorni();
            frm.NewIntervallo += FrmNewIntervallo;
            frm.Show();
        }
        void FrmNewIntervallo(object sender, SchedaLunghezzaPeriodo.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Intervallo);
            if (tvListini.SelectedNode.Equals(NodoIntervalli))
            {
                lvListini.AddNewItem(e.Intervallo);
            }
        }
        void EditIntervallo(IntervalloGiorni p)
        {
            SchedaLunghezzaPeriodo frm = new SchedaLunghezzaPeriodo();
            frm.MdiParent = this.MdiParent;
            frm.Intervallo = p;
            frm.UpdIntervallo += FrmUpdIntervallo;
            frm.Show();
        }
        void FrmUpdIntervallo(object sender, SchedaLunghezzaPeriodo.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Intervallo);
            lvListini.UpdateItem(e.Intervallo);
        }
        #endregion

        #region gestione Stagionalita
        private void NewStagionalita()
        {
            SchedaStagionalita frm = new SchedaStagionalita();
            frm.MdiParent = this.MdiParent;
            frm.Stagionalita = new Stagionalita();
            frm.NewStagionalita += FrmNewStagionalita;
            frm.Show();
        }
        void FrmNewStagionalita(object sender, SchedaStagionalita.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Stagionalita);
            TreeNode nodo = NodoStagionalita.Nodes.Add("s:" + e.Stagionalita.ID.ToString(), e.Stagionalita.Descrizione);
            nodo.Tag = e.Stagionalita;
            if (tvListini.SelectedNode.Equals(NodoStagionalita))
            {
                lvListini.AddNewItem(e.Stagionalita);
            }
        }
        void EditStagionalita(Stagionalita p)
        {
            SchedaStagionalita frm = new SchedaStagionalita();
            frm.MdiParent = this.MdiParent;
            frm.Stagionalita = p;
            frm.UpdStagionalita += FrmUpdStagionalita;
            frm.Show();
        }
        void FrmUpdStagionalita(object sender, SchedaStagionalita.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Stagionalita);
            lvListini.UpdateItem(e.Stagionalita);

            foreach (TreeNode nodo in NodoStagionalita.Nodes)
            {
                if (e.Stagionalita.Equals(nodo.Tag as Stagionalita))
                {
                    nodo.Text = e.Stagionalita.Descrizione;
                    nodo.Tag = e.Stagionalita;
                }
            }
        }
        #endregion

        #region gestione Periodi
        private void NewPeriodi()
        {
            TreeNode nodoP = tvListini.SelectedNode;
            Stagionalita s = nodoP.Tag as Stagionalita;

            SchedaPeriodi frm = new SchedaPeriodi();
            frm.MdiParent = this.MdiParent;
            frm.Periodo = new Periodi() { Stagionalita=s, Dal= DateTime.Today, Al = DateTime.Today };
            frm.NewPeriodo += FrmNewPeriodi;
            frm.Show();
        }
        void FrmNewPeriodi(object sender, SchedaPeriodi.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Periodo);
            TreeNode nodoPadre = NodoStagionalita.Nodes["s:" + e.Periodo.Stagionalita.ID.ToString()];
            TreeNode nodo = nodoPadre.Nodes.Add("ps:" + e.Periodo.ID.ToString(), e.Periodo.Dal.ToShortDateString() + " -> " + e.Periodo.Al.ToShortDateString());
            nodo.Tag = e.Periodo;
            if (tvListini.SelectedNode.Equals(nodoPadre))
            {
                lvListini.AddNewItem(e.Periodo);
            }
        }
        void EditPeriodi(Periodi p)
        {
            SchedaPeriodi frm = new SchedaPeriodi();
            frm.MdiParent = this.MdiParent;
            frm.Periodo = p;
            frm.UpdPeriodo += FrmUpdPeriodi;
            frm.Show();
        }
        void FrmUpdPeriodi(object sender, SchedaPeriodi.ModifiedEventArgs e)
        {
            //TreeNode nodoPadre = NodoStagionalita.Nodes["s:" + e.Periodo.Stagionalita.ID.ToString()];
            //foreach (TreeNode nodo in nodoPadre.Nodes)
            //{
            //    if (e.Periodo.Equals(nodo.Tag as Periodi))
            //    {
            //        RepositoryCreator.repoTariffe.Save(e.Periodo);
            //        nodo.Text = e.Periodo.Dal.ToShortDateString() + " -> " + e.Periodo.Al.ToShortDateString();
            //        nodo.Tag = e.Periodo;
            //    }
            //}
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(e.Periodo);
            lvListini.UpdateItem(e.Periodo);
        }
        #endregion

        #region gestione pacchetto
        private void NewPacchetto()
        {
            SchedaPacchetto frm = new SchedaPacchetto();
            frm.MdiParent = this.MdiParent;
            frm.Pacchetto = new Pacchetto();
            frm.NewPacchetto += FrmNewPacchetto;
            frm.Show();
        }
        void FrmNewPacchetto(object sender, SchedaPacchetto.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Pacchetto);
            TreeNode nodo = NodoPacchetti.Nodes.Add("pp:" + e.Pacchetto.ID.ToString(), e.Pacchetto.Descrizione);
            nodo.Tag = e.Pacchetto;
            if (tvListini.SelectedNode.Equals(NodoPacchetti))
            {
                lvListini.AddNewItem(e.Pacchetto);
            }
        }
        void EditPacchetto(Pacchetto p)
        {
            SchedaPacchetto frm = new SchedaPacchetto();
            frm.MdiParent = this.MdiParent;
            frm.Pacchetto = p;
            frm.UpdPacchetto += FrmUpdPacchetto;
            frm.Show();
        }
        void FrmUpdPacchetto(object sender, SchedaPacchetto.ModifiedEventArgs e)
        {
            foreach (TreeNode nodo in NodoPacchetti.Nodes)
            {
                if (e.Pacchetto.Equals(nodo.Tag as Pacchetto))
                {
                    Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Pacchetto);
                    nodo.Text = e.Pacchetto.Descrizione;
                    nodo.Tag = e.Pacchetto;
                }
            }
            lvListini.UpdateItem(e.Pacchetto);
        }
        #endregion

        #region gestione materiale
        private void NewMateriale()
        {
            SchedaMateriale frm = new SchedaMateriale();
            frm.MdiParent = this.MdiParent;
            frm.Materiale = new Materiale();
            frm.NewMateriale += FrmNewMateriale;
            frm.Show();
        }
        void FrmNewMateriale(object sender, SchedaMateriale.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Materiale);
            if (tvListini.SelectedNode.Equals(NodoMateriale))
            {
                lvListini.AddNewItem(e.Materiale);
            }
        }
        void EditMateriale(Materiale p)
        {
            SchedaMateriale frm = new SchedaMateriale();
            frm.MdiParent = this.MdiParent;
            frm.Materiale = p;
            frm.UpdMateriale += FrmUpdMateriale;
            frm.Show();
        }
        void FrmUpdMateriale(object sender, SchedaMateriale.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Materiale);
            lvListini.UpdateItem(e.Materiale);
        }
        #endregion

        #region gestione iva
        private void NewIva()
        {
            SchedaIva frm = new SchedaIva();
            frm.MdiParent = this.MdiParent;
            frm.Iva = new Iva();
            frm.NewIva += FrmNewIva;
            frm.Show();
        }
        void FrmNewIva(object sender, SchedaIva.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Iva);
            if (tvListini.SelectedNode.Equals(NodoIva))
            {
                lvListini.AddNewItem(e.Iva);
            }
        }
        void EditIva(Iva p)
        {
            SchedaIva frm = new SchedaIva();
            frm.MdiParent = this.MdiParent;
            frm.Iva = p;
            frm.UpdIva += FrmUpdIva;
            frm.Show();
        }
        void FrmUpdIva(object sender, SchedaIva.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Iva);
            lvListini.UpdateItem(e.Iva);
        }
        #endregion

        #region Buoni
        private void NewBuono()
        {
            SchedaBuono frm = new SchedaBuono();
            frm.MdiParent = this.MdiParent;
            frm.Buono = new Buono();
            frm.NewBuono += FrmNewBuono;
            frm.Show();
        }
        void FrmNewBuono(object sender, SchedaBuono.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(e.Buono);
            if (tvListini.SelectedNode.Equals(NodoBuoni))
            {
                lvListini.AddNewItem(e.Buono);
            }
        }
        void EditBuono(Buono p)
        {
            SchedaBuono frm = new SchedaBuono();
            frm.MdiParent = this.MdiParent;
            frm.Buono = p;
            frm.UpdBuono += FrmUpdBuono;
            frm.Show();
        }
        void FrmUpdBuono(object sender, SchedaBuono.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(e.Buono);
            lvListini.UpdateItem(e.Buono);
        }
        #endregion


        #region gestione composizione pacchetto
        private void NewComposizione()
        {
            TreeNode nodoP = tvListini.SelectedNode;
            Pacchetto p = nodoP.Tag as Pacchetto;

            SchedaComposizionePacchetto frm = new SchedaComposizionePacchetto();
            frm.MdiParent = this.MdiParent;
            frm.Composizione = new ComposizionePacchetto() { Pacchetto=p , Qta=1};
            frm.NewComposizione += FrmNewComposizione;
            frm.Show();
        }
        void FrmNewComposizione(object sender, SchedaComposizionePacchetto.ModifiedEventArgs e)
        {
            TreeNode nodoP = NodoPacchetti.Nodes["pp:" + e.Composizione.Pacchetto.ID.ToString()];

            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Composizione);
            if (tvListini.SelectedNode.Equals(nodoP))
            {
                lvListini.AddNewItem(e.Composizione);
            }
        }
        void EditComposizione(ComposizionePacchetto p)
        {
            SchedaComposizionePacchetto frm = new SchedaComposizionePacchetto();
            frm.MdiParent = this.MdiParent;
            frm.Composizione = p;
            frm.UpdComposizione += FrmUpdComposizione;
            frm.Show();
        }
        void FrmUpdComposizione(object sender, SchedaComposizionePacchetto.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Save(e.Composizione);
            lvListini.UpdateItem(e.Composizione);
        }
        #endregion

        private void TvListiniAfterSelect(object sender, TreeViewEventArgs e)
        {
            lvListini.Items.Clear();
            if (e.Node.Equals(NodoListini))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetListini());
                return;
            }

            if (e.Node.Equals(NodoPosizioni))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetPosizioni());
                return;
            }
            if (e.Node.Equals(NodoIntervalli))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetIntervalloGiorni());
                return;
            }
            if (e.Node.Equals(NodoStagionalita))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita());
                return;
            }
            if (e.Node.Name.StartsWith("s:"))// stagionalita
            {
                Stagionalita s = e.Node.Tag as Stagionalita;
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita().Single(st => st.ID == s.ID).Periodi);
                return;
            }
            if (e.Node.Equals(NodoMateriale))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetMateriale());
                return;
            }
            if (e.Node.Equals(NodoPacchetti))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti());
                return;
            }
            if (e.Node.Equals(NodoIva))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetTabellaIva());
                return;
            }
            if (e.Node.Equals(NodoBuoni))
            {
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetBuoni());
                return;
            }

            
            if (e.Node.Name.StartsWith("pp:"))// PACCHETTI
            {
                Pacchetto nodo = e.Node.Tag as Pacchetto;
                lvListini.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti().Single(pa => pa.ID == nodo.ID).Composizione);
                return;
            }
            if (e.Node.Equals(NodoTariffe))
            {
                CaricaSottoalberoTariffe();
                return;
            }
            if (e.Node.Name.StartsWith("tp:"))
            {
                TreeNode nodoP = e.Node.Parent;

                lvListini.Columns.Clear();
                lvListini.Items.Clear();
                lvListini.Columns.Add("Azione");
                lvListini.Items.Add(string.Format("Fai doppio clic per le tariffe {0} {1}",((Listino)nodoP.Tag).Descrizione, ((Pacchetto)e.Node.Tag).Descrizione ));
                
                lvListini.Items[0].Tag = new Tuple<Listino, Pacchetto>(nodoP.Tag as Listino, e.Node.Tag as Pacchetto);
                lvListini.Columns[0].Width = -1;
                return;
            }




        }

        private void BtnEditClick(object sender, EventArgs e)
        {
            if (lvListini.SelectedItems.Count == 0) return;
            foreach (ListViewItem item in lvListini.SelectedItems)
            {
                object o = item.Tag;

                if (o.GetType().Equals(typeof(Posizione)))
                {
                    EditPosizione(o as Posizione);
                    return;
                }
                if (o.GetType().Equals(typeof(IntervalloGiorni)))
                {
                    EditIntervallo(o as IntervalloGiorni);
                    return;
                }
                if (o.GetType().Equals(typeof(Stagionalita)))
                {
                    EditStagionalita(o as Stagionalita);
                    return;
                }
                if (o.GetType().Equals(typeof(Periodi)))
                {
                    EditPeriodi(o as Periodi);
                    return;
                }
                if (o.GetType().Equals(typeof(Materiale)))
                {
                    EditMateriale(o as Materiale);
                    return;
                }
                if (o.GetType().Equals(typeof(Pacchetto)))
                {
                    EditPacchetto(o as Pacchetto);
                    return;
                }
                if (o.GetType().Equals(typeof(Iva)))
                {
                    EditIva(o as Iva);
                    return;
                }
                if (o.GetType().Equals(typeof(Buono)))
                {
                    EditBuono(o as Buono);
                    return;
                }
                if (o.GetType().Equals(typeof(Listino)))
                {
                    EditListino(o as Listino);
                    return;
                }
                if (o.GetType().Equals(typeof(ComposizionePacchetto)))
                {
                    EditComposizione(o as ComposizionePacchetto);
                    return;
                }
                if (o.GetType().Equals(typeof(Tuple<Listino,Pacchetto>)))
                {
                    {
                        GrigliaTariffe frm = new GrigliaTariffe();
                        frm.Listino = (o as Tuple<Listino, Pacchetto>).Item1;
                        frm.Pacchetto = (o as Tuple<Listino, Pacchetto>).Item2;
                        frm.MdiParent = this.MdiParent;
                        frm.Show();
                    }
                    return;
                }

            }
        }

        private void BtnDeleteClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confermi la cancellazione delle voci selezionate ?", "Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                return;

            if (lvListini.SelectedItems.Count == 0) return;

            List<Posizione> lpos = new List<Posizione>();
            List<IntervalloGiorni> lint = new List<IntervalloGiorni>();
            List<Stagionalita> lstag = new List<Stagionalita>();
            List<Periodi> lperiodi = new List<Periodi>();
            List<Materiale> lmat = new List<Materiale>();
            List<Pacchetto> lpacc = new List<Pacchetto>();
            List<Listino> llist = new List<Listino>();
            List<ComposizionePacchetto> lcomp = new List<ComposizionePacchetto>();
            List<Buono> lbuoni = new List<Buono>();

            foreach (ListViewItem item in lvListini.SelectedItems)
            {
                object o = item.Tag;

                if (o.GetType().Equals(typeof(Posizione)))
                {
                    lpos.Add(o as Posizione);
                }
                if (o.GetType().Equals(typeof(Buono)))
                {
                    lbuoni.Add(o as Buono);
                }
                if (o.GetType().Equals(typeof(IntervalloGiorni)))
                {
                    lint.Add(o as IntervalloGiorni);
                }
                if (o.GetType().Equals(typeof(Stagionalita)))
                {
                    lstag.Add(o as Stagionalita);
                }
                if (o.GetType().Equals(typeof(Periodi)))
                {
                    lperiodi.Add(o as Periodi);
                }
                if (o.GetType().Equals(typeof(Materiale)))
                {
                    lmat.Add(o as Materiale);
                }
                if (o.GetType().Equals(typeof(Pacchetto)))
                {
                    lpacc.Add(o as Pacchetto);
                }
                if (o.GetType().Equals(typeof(Listino)))
                {
                    llist.Add(o as Listino);
                }
                if (o.GetType().Equals(typeof(ComposizionePacchetto)))
                {
                    lcomp.Add(o as ComposizionePacchetto);
                }

            }
            lpos.ForEach(z => DeleteItem(z));
            lint.ForEach(s => DeleteItem(s));
            lstag.ForEach(s => DeleteItem(s));
            lperiodi.ForEach(s => DeleteItem(s));
            lmat.ForEach(s => DeleteItem(s));
            lpacc.ForEach(s => DeleteItem(s));
            llist.ForEach(s => DeleteItem(s));
            lcomp.ForEach(s => DeleteItem(s));
            lbuoni.ForEach(s => DeleteItem(s));
        }

        void DeleteItem<T>(T item)
        {
            if (typeof(T).Equals(typeof(Buono)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Delete(item as Buono);
                lvListini.DeleteItem(item as Buono);
            }
            if (typeof(T).Equals(typeof(Posizione)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Delete(item as Posizione);
                lvListini.DeleteItem(item as Posizione);
            }
            if (typeof(T).Equals(typeof(IntervalloGiorni)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Delete(item as IntervalloGiorni);
                lvListini.DeleteItem(item as IntervalloGiorni);
            }
            if (typeof(T).Equals(typeof(Stagionalita)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Delete(item as Stagionalita);
                lvListini.DeleteItem(item as Stagionalita);
                NodoStagionalita.Nodes.Remove(NodoStagionalita.Nodes["s:" + (item as Stagionalita).ID.ToString()]);
            }
            if (typeof(T).Equals(typeof(Periodi)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Delete(item as Periodi);
                lvListini.DeleteItem(item as Periodi);
                TreeNode nodoP = NodoStagionalita.Nodes["s:" + (item as Periodi).Stagionalita.ID.ToString()];

                if (nodoP.Nodes.ContainsKey("ps:" + (item as Periodi).ID.ToString()))
                    nodoP.Nodes.Remove(nodoP.Nodes["ps:" + (item as Periodi).ID.ToString()]);

            }
            if (typeof(T).Equals(typeof(Materiale)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Delete(item as Materiale);
                lvListini.DeleteItem(item as Materiale);
            }
            if (typeof(T).Equals(typeof(Pacchetto)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Delete(item as Pacchetto);
                lvListini.DeleteItem(item as Pacchetto);
                NodoPacchetti.Nodes.Remove(NodoPacchetti.Nodes["pp:" + (item as Pacchetto).ID.ToString()]);
            }
            if (typeof(T).Equals(typeof(Listino)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Delete(item as Listino);
                lvListini.DeleteItem(item as Listino);
            }
            if (typeof(T).Equals(typeof(ComposizionePacchetto)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.Delete(item as ComposizionePacchetto);
                lvListini.DeleteItem(item as ComposizionePacchetto);
            }
        }

        private void LvListiniMouseDoubleClick(object sender, MouseEventArgs e)
        {
            BtnEditClick(this, EventArgs.Empty);
        }

        private void lvListini_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

  
    }
}

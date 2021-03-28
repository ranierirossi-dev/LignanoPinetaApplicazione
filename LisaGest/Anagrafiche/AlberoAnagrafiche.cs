using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Proxy;

namespace DrBeachAdmin.Anagrafiche
{
    public partial class AlberoAnagrafiche : Form
    {
        private Repository.ManagerArchivi.MgrAnagrafiche repoAnagrafiche = Program.ProxyProgramma.RepositoryAttivo.RepoAna;
        
        private TreeNode NodoConvenzioni { get { return tv.Nodes["convenzioni"]; } }
        private TreeNode NodoNominativi { get { return tv.Nodes["nominativi"]; } }
        private TreeNode NodoOperatori { get { return tv.Nodes["operatori"]; } }
        private TreeNode NodoBagnini { get { return tv.Nodes["bagnini"]; } }
        private TreeNode NodoPuntivendita { get { return tv.Nodes["puntivendita"]; } }
        public AlberoAnagrafiche()
        {
            InitializeComponent();
        }
        private void AlberoAnagrafiche_Load(object sender, EventArgs e)
        {
            CaricamentoAlbero();
        }
        void CaricamentoAlbero()
        {
            tv.Nodes.Add("bagnini", "Bagnini");
            tv.Nodes.Add("operatori", "Operatori");
            tv.Nodes.Add("puntivendita", "Punti vendita");
            tv.Nodes.Add("convenzioni", "Convenzioni");
            tv.Nodes.Add("nominativi", "Nominativi");
        }

        #region gestione punto vendita
        private void NewPunto()
        {
            SchedaPuntovendita frm = new SchedaPuntovendita();
            frm.MdiParent = this.MdiParent;
            frm.Punto = new PuntoVendita();
            frm.NewPunto += FrmNewPunto;
            frm.Show();
        }
        void FrmNewPunto(object sender, SchedaPuntovendita.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Punto);
            if (tv.SelectedNode.Equals(NodoPuntivendita))
            {
                lv.AddNewItem(e.Punto);
            }
        }
        void EditPunto(PuntoVendita p)
        {
            SchedaPuntovendita frm = new SchedaPuntovendita();
            frm.MdiParent = this.MdiParent;
            frm.Punto = p;
            frm.UpdPunto += FrmUpdPunto;
            frm.Show();
        }
        void FrmUpdPunto(object sender, SchedaPuntovendita.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Punto);
            lv.UpdateItem(e.Punto);
        }
        #endregion
        #region gestione convenzione
        private void NewConvenzione()
        {
            SchedaConvenzione frm = new SchedaConvenzione();
            frm.MdiParent = this.MdiParent;
            frm.Convenzione = new Convenzione();
            frm.NewConvenzione += FrmNewConvenzione;
            frm.Show();
        }
        void FrmNewConvenzione(object sender, SchedaConvenzione.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Convenzione);
            if (tv.SelectedNode.Equals(NodoConvenzioni))
            {
                lv.AddNewItem(e.Convenzione);
            }
        }
        void EditConvenzione(Convenzione p)
        {
            SchedaConvenzione frm = new SchedaConvenzione();
            frm.MdiParent = this.MdiParent;
            frm.Convenzione = p;
            frm.UpdConvenzione += FrmUpdConvenzione;
            frm.Show();
        }
        void FrmUpdConvenzione(object sender, SchedaConvenzione.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Convenzione);
            lv.UpdateItem(e.Convenzione);
        }
        #endregion
        #region gestione nominativo
        private void NewNominativo()
        {
            SchedaNominativo frm = new SchedaNominativo();
            frm.MdiParent = this.MdiParent;
            frm.Nominativo = new Nominativo();
            frm.NewNominativo += FrmNewNominativo;
            frm.Show();
        }
        void FrmNewNominativo(object sender, SchedaNominativo.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Nominativo);
            if (tv.SelectedNode.Equals(NodoNominativi))
            {
                lv.AddNewItem(e.Nominativo);
            }
        }
        void EditNominativo(Nominativo p)
        {
            SchedaNominativo frm = new SchedaNominativo();
            frm.MdiParent = this.MdiParent;
            frm.Nominativo = p;
            frm.UpdNominativo += FrmUpdNominativo;
            frm.Show();
        }
        void FrmUpdNominativo(object sender, SchedaNominativo.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Nominativo);
            lv.UpdateItem(e.Nominativo);
        }
        #endregion
        #region gestione operatore
        private void NewOperatore()
        {
            SchedaOperatore frm = new SchedaOperatore();
            frm.MdiParent = this.MdiParent;
            frm.Operatore = new Operatore();
            frm.NewOperatore += FrmNewOperatore;
            frm.Show();
        }
        void FrmNewOperatore(object sender, SchedaOperatore.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Operatore);
            if (tv.SelectedNode.Equals(NodoOperatori))
            {
                lv.AddNewItem(e.Operatore);
            }
        }
        void EditOperatore(Operatore p)
        {
            SchedaOperatore frm = new SchedaOperatore();
            frm.MdiParent = this.MdiParent;
            frm.Operatore = p;
            frm.UpdOperatore += FrmUpdOperatore;
            frm.Show();
        }
        void FrmUpdOperatore(object sender, SchedaOperatore.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Operatore);
            lv.UpdateItem(e.Operatore);
        }
        #endregion

        #region gestione bagnino
        private void NewBagnino()
        {
            SchedaBagnino frm = new SchedaBagnino();
            frm.MdiParent = this.MdiParent;
            frm.Bagnino = new Bagnino();
            frm.New += FrmNewBagnino;
            frm.Show();
        }
        void FrmNewBagnino(object sender, SchedaBagnino.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Bagnino);
            if (tv.SelectedNode.Equals(NodoBagnini))
            {
                lv.AddNewItem(e.Bagnino);
            }
        }
        void EditBagnino(Bagnino p)
        {
            SchedaBagnino frm = new SchedaBagnino();
            frm.MdiParent = this.MdiParent;
            frm.Bagnino = p;
            frm.Upd += FrmUpdBagnino;
            frm.Show();
        }
        void FrmUpdBagnino(object sender, SchedaBagnino.ModifiedEventArgs e)
        {
            repoAnagrafiche.Save(e.Bagnino);
            lv.UpdateItem(e.Bagnino);
        }
        #endregion










        private void TvAfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Equals(NodoConvenzioni))
                lv.ListaNavigazione(repoAnagrafiche.GetConvenzioni());

            if (e.Node.Equals(NodoOperatori))
                lv.ListaNavigazione(repoAnagrafiche.GetOperatori());

            if (e.Node.Equals(NodoBagnini))
                lv.ListaNavigazione(repoAnagrafiche.GetBagnini());

            if (e.Node.Equals(NodoPuntivendita))
                lv.ListaNavigazione(repoAnagrafiche.GetPuntivendita());

            if (e.Node.Equals(NodoNominativi))
                lv.ListaNavigazione(repoAnagrafiche.GetNominativi());

            if (e.Node.Name.StartsWith("pv:"))
            {
                PuntoVendita pv = e.Node.Tag as PuntoVendita;
                lv.ListaNavigazione(pv.Settori); 
            }

        }
        private void BtnEditClick(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0) return;
            foreach (ListViewItem item in lv.SelectedItems)
            {
                object o = item.Tag;

                if (o.GetType().Equals(typeof(Nominativo)))
                {
                    EditNominativo(o as Nominativo);
                    return;
                }
                if (o.GetType().Equals(typeof(Convenzione)))
                {
                    EditConvenzione(o as Convenzione);
                    return;
                }
                if (o.GetType().Equals(typeof(Operatore)))
                {
                    EditOperatore(o as Operatore);
                    return;
                }
                if (o.GetType().Equals(typeof(Bagnino)))
                {
                    EditBagnino(o as Bagnino);
                    return;
                }
                if (o.GetType().Equals(typeof(PuntoVendita)))
                {
                    EditPunto(o as PuntoVendita);
                    return;
                }
            }

        }
        private void LvSelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LvMouseDoubleClick(object sender, MouseEventArgs e)
        {
            BtnEditClick(this, EventArgs.Empty);
        }
        private void BtnNewClick(object sender, EventArgs e)
        {
            if (tv.SelectedNode.Equals(NodoNominativi))
            {
                NewNominativo();
            }
            if (tv.SelectedNode.Equals(NodoConvenzioni))
            {
                NewConvenzione();
            }
            if (tv.SelectedNode.Equals(NodoOperatori))
            {
                NewOperatore();
            }
            if (tv.SelectedNode.Equals(NodoBagnini))
            {
                NewBagnino();
            }
            if (tv.SelectedNode.Equals(NodoPuntivendita))
            {
                NewPunto();
            }

        }
        void DeleteItem<T>(T item)
        {
            if (typeof(T).Equals(typeof(Convenzione)))
            {
                repoAnagrafiche.Delete(item as Convenzione);
                lv.DeleteItem(item as Convenzione);
            }
            if (typeof(T).Equals(typeof(Operatore)))
            {
                repoAnagrafiche.Delete(item as Operatore);
                lv.DeleteItem(item as Operatore);
            }
            if (typeof(T).Equals(typeof(PuntoVendita)))
            {
                repoAnagrafiche.Delete(item as PuntoVendita);
                lv.DeleteItem(item as PuntoVendita);
            }
            if (typeof(T).Equals(typeof(Nominativo)))
            {
                repoAnagrafiche.Delete(item as Nominativo);
                lv.DeleteItem(item as Nominativo);
            }
        }
        private void BtnDeleteClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confermi la cancellazione delle voci selezionate ?", "Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                return;

            if (lv.SelectedItems.Count == 0) return;

            List<Operatore> loperatore = new List<Operatore>();
            List<PuntoVendita> lpunto = new List<PuntoVendita>();
            List<Convenzione> lconv = new List<Convenzione>();
            List<Nominativo> lnomi = new List<Nominativo>();

            foreach (ListViewItem item in lv.SelectedItems)
            {
                object o = item.Tag;

                if (o.GetType().Equals(typeof(Operatore)))
                {
                    loperatore.Add(o as Operatore);
                }
                if (o.GetType().Equals(typeof(PuntoVendita)))
                {
                    lpunto.Add(o as PuntoVendita);
                }
                if (o.GetType().Equals(typeof(Convenzione)))
                {
                    lconv.Add(o as Convenzione);
                }
                if (o.GetType().Equals(typeof(Nominativo)))
                {
                    lnomi.Add(o as Nominativo);
                }
            }
            loperatore.ForEach(z => DeleteItem(z));
            lpunto.ForEach(s => DeleteItem(s));
            lconv.ForEach(s => DeleteItem(s));
            lnomi.ForEach(s => DeleteItem(s));
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Mappa;
using Repository.Proxy;

namespace DrBeachAdmin.Mappa
{
    public partial class AlberoMappa : Form
    {

        public AlberoMappa()
        {
            InitializeComponent();
        }

        private void AlberoSettori_Load(object sender, EventArgs e)
        {
            CaricamentoAlbero();
        }

        private void CaricamentoAlbero()
        {
            TreeNode nodoZone = tvZone.Nodes.Add("zone", "Zone");
            List<Zona> zone = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetZone();
            foreach (Zona zona in zone)
            {
                TreeNode nodoZona = nodoZone.Nodes.Add("z:" + zona.ID.ToString(), zona.Descrizione);
                nodoZona.Tag = zona;
                foreach (Settore settore in zona.Settori)
                {
                    TreeNode sub = nodoZona.Nodes.Add("s:" + settore.ID.ToString(), settore.Descrizione);
                    sub.Tag = settore;
                }
            }
        }

        private void TvZoneAfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Equals(tvZone.Nodes["zone"]))
            {
                lvZone.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetZone());
            }
            if (e.Node.Name.StartsWith("z:"))
            {
                Zona zona = e.Node.Tag as Zona;
                lvZone.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetZone().Single(z => z.ID == zona.ID).Settori);
            }

            if (e.Node.Name.StartsWith("s:"))
            {
                
                Settore s = e.Node.Tag as Settore;

                lvZone.Columns.Clear();
                lvZone.Items.Clear();
                lvZone.Columns.Add("Azione");
                
                lvZone.Items.Add(string.Format("griglia {0}",s.Descrizione) , string.Format("Fai doppio clic per l'inserimento del settore {0} in modalità griglia", s.Descrizione),0);
                lvZone.Items[0].Tag = new Tuple<Settore, string>(s, "griglia");
                lvZone.Items.Add(string.Format("excellike {0}",s.Descrizione) , string.Format("Fai doppio clic per l'inserimento del settore {0} in modalità Excel", s.Descrizione),0);
                lvZone.Items[1].Tag = new Tuple<Settore, string>(s, "excel");
                lvZone.Items.Add(string.Format("elementi grafici {0}", s.Descrizione), string.Format("Fai doppio clic per l'inserimento di elementi grafici in {0} in modalità Excel", s.Descrizione), 0);
                lvZone.Items[2].Tag = new Tuple<Settore, string>(s, "elementi");

                lvZone.Columns[0].Width = -1;
                return;
            }

        }

        private void MappaSettoreGriglia(Settore s)
        {
            DispoInternet frm = new DispoInternet();
            frm.MdiParent = this.MdiParent;
            frm.Settore = s;
            frm.Show();


            //PostiSettore frm = new PostiSettore();
            //frm.MdiParent = this.MdiParent;
            //frm.Settore = s;
            //frm.Show();
        }

        private void MappaSettoreExcelLike(Settore s)
        {
            MappaExcelStyle frm = new MappaExcelStyle();
            frm.MdiParent = this.MdiParent;
            frm.Settore = s;
            frm.Show();
        }

        private void ElementiGraficiExcelLike(Settore s)
        {
            ElementiGraficiExcelStyle frm = new ElementiGraficiExcelStyle();
            frm.MdiParent = this.MdiParent;
            frm.Settore = s;
            frm.Show();
        }

        #region gestione zona
        private void NewZona()
        {
            SchedaZona frm = new SchedaZona();
            frm.Zona = new Zona();
            frm.NewZona += FrmNewZona;
            frm.Show();
        }
        void FrmNewZona(object sender, SchedaZona.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(e.Zona);
            TreeNode nodo = tvZone.Nodes["zone"].Nodes.Add("z:" + e.Zona.ID.ToString(), e.Zona.Descrizione);
            nodo.Tag = e.Zona;
            if (tvZone.SelectedNode.Equals(tvZone.Nodes["zone"]))
            {
                lvZone.AddNewItem(e.Zona);
            }
        }
        void EditZona(Zona z)
        {
            SchedaZona frm = new SchedaZona();
            frm.Zona = z;
            frm.UpdZona += FrmUpdZona;
            frm.Show();
        }
        void FrmUpdZona(object sender, SchedaZona.ModifiedEventArgs e)
        {
            foreach (TreeNode nodo in tvZone.Nodes["zone"].Nodes)
            {
                if (e.Zona.Equals(nodo.Tag as Zona))
                {
                    Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(e.Zona);
                    nodo.Text = e.Zona.Descrizione;
                    nodo.Tag = e.Zona;
                }
            }
            lvZone.UpdateItem(e.Zona);
        }        
        #endregion

        #region gestione settore

        private void NewSettore()
        {
            if (tvZone.SelectedNode.Level == 1)
            {
                Zona z = tvZone.SelectedNode.Tag as Zona;
                SchedaSettore frm = new SchedaSettore();
                frm.Settore = new Settore() { Descrizione = "Nuovo settore", Zona = z };
                frm.NewSettore += FrmNewSettore;
                frm.Show();
            }
        }

        void FrmNewSettore(object sender, SchedaSettore.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(e.Settore);
            foreach (TreeNode nodo in tvZone.Nodes["zone"].Nodes)
            {
                if (e.Settore.Zona.Equals(nodo.Tag as Zona))
                {
                    TreeNode s = nodo.Nodes.Add(e.Settore.ID.ToString(), e.Settore.Descrizione);
                    s.Tag = e.Settore;
                    if (tvZone.SelectedNode.Equals(nodo))
                    {
                        lvZone.AddNewItem(e.Settore);
                    }
                }
            }
        }

        void EditSettore(Settore s)
        {
            SchedaSettore frm = new SchedaSettore();
            frm.Settore = s;
            frm.UpdSettore += FrmUpdSettore;
            frm.Show();
        }

        void FrmUpdSettore(object sender, SchedaSettore.ModifiedEventArgs e)
        {
            foreach (TreeNode nodo in tvZone.Nodes["zone"].Nodes)// NODI DELLE ZONE
            {
                foreach (TreeNode settore in nodo.Nodes)
                {
                    if (e.Settore.Equals(settore.Tag as Settore))
                    {
                        Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(e.Settore);
                        settore.Text = e.Settore.Descrizione;
                        settore.Tag = e.Settore;
                    }
                }
            }
            lvZone.UpdateItem(e.Settore);
        }

        #endregion

        private void LvZoneMouseDoubleClick(object sender, MouseEventArgs e)
        {
            BtnEditClick(sender, EventArgs.Empty);
        }

        private void BtnNewClick(object sender, EventArgs e)
        {
            if (tvZone.SelectedNode.Level == 0)
            {
                NewZona();
            }
            if (tvZone.SelectedNode.Level == 1)
            {
                NewSettore();
            }
        }

        private void BtnEditClick(object sender, EventArgs e)
        {
            if (lvZone.SelectedItems.Count == 0) return;


            foreach (ListViewItem item in lvZone.SelectedItems)
            {

                object o = item.Tag;

                if (o.GetType().Equals(typeof(Zona)))
                {
                    EditZona(o as Zona);
                }

                if (o.GetType().Equals(typeof(Settore)))
                {
                    EditSettore(o as Settore);
                }

                if (o.GetType().Equals(typeof(Tuple<Settore,string>)))
                {
                    switch ((o as Tuple<Settore,string>).Item2.ToString())
                    {
                        case "griglia":
                            MappaSettoreGriglia((o as Tuple<Settore, string>).Item1);
                            break;
                        case "excel":
                            MappaSettoreExcelLike((o as Tuple<Settore, string>).Item1);
                            break;
                        case "elementi":
                            ElementiGraficiExcelLike((o as Tuple<Settore, string>).Item1);
                            break;
                        default:
                            break;
                    }
                }
                

            }
        }

        private void BtnDeleteClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confermi la cancellazione delle voci selezionate ?", "Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                return;

            if (lvZone.SelectedItems.Count == 0) return;

            List<Zona> lz = new List<Zona>();
            List<Settore> ls = new List<Settore>();
            
            foreach (ListViewItem item in lvZone.SelectedItems)
            {
                object o = item.Tag;

                if (o.GetType().Equals(typeof(Zona)))
                {
                    lz.Add(o as Zona);
                }
                if (o.GetType().Equals(typeof(Settore)))
                {
                    ls.Add(o as Settore);
                }
            }
            lz.ForEach(z => DeleteItem(z));
            ls.ForEach(s => DeleteItem(s));
        }

        void DeleteItem<T>(T item)
        { 
            if (typeof(T).Equals(typeof(Zona)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(item as Zona);
                lvZone.DeleteItem(item as Zona);
                tvZone.Nodes["zone"].Nodes.Remove(tvZone.Nodes["zone"].Nodes["z:" + (item as Zona).ID.ToString()]);
            }
            if (typeof(T).Equals(typeof(Settore)))
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(item as Settore);
                lvZone.DeleteItem(item as Settore);
                tvZone.Nodes["zone"].Nodes["z:" + (item as Settore).Zona.ID.ToString()].Nodes.Remove(
                    tvZone.Nodes["zone"].Nodes["z:" + (item as Settore).Zona.ID.ToString()].Nodes["s:" + (item as Settore).ID.ToString()]
                    );
            }
        }

        private void lvZone_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



    }
}

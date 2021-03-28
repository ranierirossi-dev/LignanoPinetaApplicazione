using Repository.Listini;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DrBeachAdmin.Listini
{
    public partial class SchedaListino : Form
    {
        public Listino Listino { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdListino;
        public event EventHandler<ModifiedEventArgs> NewListino;
        public class ModifiedEventArgs : EventArgs
        {
            public Listino Listino { get; set; }
        }

        public SchedaListino()
        {
            InitializeComponent();
        }

        private void SchedaListino_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Listino, "ID");
            txtDescrizione.DataBindings.Add("text", Listino, "descrizione");
        }


        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Listino.ID == 0)
            {
                if (NewListino != null)
                    NewListino(this, new ModifiedEventArgs() { Listino = this.Listino });
            }
            else
            {
                if (UpdListino != null)
                    UpdListino(this, new ModifiedEventArgs() { Listino = this.Listino });
            }
            Close();
        }

    }
}

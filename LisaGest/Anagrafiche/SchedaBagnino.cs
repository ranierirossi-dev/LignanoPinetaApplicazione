using Repository.Anagrafiche;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DrBeachAdmin.Anagrafiche
{
    public partial class SchedaBagnino : Form
    {
        public Bagnino Bagnino { get; set; }


        public event EventHandler<ModifiedEventArgs> Upd;
        public event EventHandler<ModifiedEventArgs> New;
        public class ModifiedEventArgs : EventArgs
        {
            public Bagnino Bagnino { get; set; }
        }

        public SchedaBagnino()
        {
            InitializeComponent();
        }

        private void Operatore_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Bagnino, "ID");
            txtNominativo.DataBindings.Add("text", Bagnino, "nominativo");
            txtPassword.DataBindings.Add("text", Bagnino, "password");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Bagnino.ID == 0)
            {
                New?.Invoke(this, new ModifiedEventArgs() { Bagnino = this.Bagnino });
            }
            else
            {
                Upd?.Invoke(this, new ModifiedEventArgs() { Bagnino = this.Bagnino });
            }
            Close();
        }

        private void BtnSettoriAssociatiClick(object sender, EventArgs e)
        {

        }
    }
}

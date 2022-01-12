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
    public partial class SchedaOperatore : Form
    {
        public Operatore Operatore { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdOperatore;
        public event EventHandler<ModifiedEventArgs> NewOperatore;
        public class ModifiedEventArgs : EventArgs
        {
            public Operatore Operatore { get; set; }
        }

        public SchedaOperatore()
        {
            InitializeComponent();
        }

        private void Operatore_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Operatore, "ID");
            txtNominativo.DataBindings.Add("text", Operatore, "nominativo");
            txtPassword.DataBindings.Add("text", Operatore, "password");
            chkEsterno.DataBindings.Add("checked", Operatore, "operatoreesterno");
            lblColore.DataBindings.Add("backcolor", Operatore, "colore");

        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Operatore.ID == 0)
            {
                if (NewOperatore != null)
                    NewOperatore(this, new ModifiedEventArgs() { Operatore = this.Operatore });
            }
            else
            {
                if (UpdOperatore!=null)
                    UpdOperatore(this, new ModifiedEventArgs() { Operatore = this.Operatore }); 
            }
            Close();
        }

        private void BtnSettoriAssociatiClick(object sender, EventArgs e)
        {
            SchedaOperatorePuntiVendita frm = new SchedaOperatorePuntiVendita();
            frm.Operatore = Operatore;
            frm.MdiParent = this.MdiParent;
            frm.Show();

        }

        private void lblColore_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            Operatore.Colore = cd.Color;
            lblColore.BackColor = cd.Color;

        }
    }
}

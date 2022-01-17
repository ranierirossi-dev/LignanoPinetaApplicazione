using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa.Forms
{
    public partial class InputDataSingola : Form
    {
        public DateTime MinDate { get; set; }
        public DateTime MaxDate { get; set; }

        DateTime? mdefaultDate;
        public DateTime? DefaultDate 
        { 
            get
            {
                return mdefaultDate;
            }
            set
            {
                if (value != null)
                {
                    mdefaultDate = value;
                    if (value < MinDate) mdefaultDate = MinDate;
                    if (value > MaxDate) mdefaultDate = MaxDate;

                }
            } 
        }
        public DateTime? SelectedDate { get; set; }
        public string Message { get; set; }
        public string Title { get; set; }

        public class SelectedDateEventArgs : EventArgs
        {
            public DateTime Data { get; set; }
        }

        public event EventHandler<SelectedDateEventArgs> SelectedDateEvent;

        public InputDataSingola()
        {
            InitializeComponent();
        }

        private void BtnAnnullaClick(object sender, EventArgs e)
        {
            SelectedDate = null;
            Close();
        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {
            if (SelectedDateEvent!= null)
                SelectedDateEvent(this, new SelectedDateEventArgs() {Data = dtaData.Value});

            SelectedDate = dtaData.Value;

            Close();
        }

        private void InputDataSingola_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

            dtaData.MinDate = new DateTime(1899,12,31);
            dtaData.MaxDate = new DateTime(2900,1,1);


            dtaData.MinDate = MinDate;
            dtaData.MaxDate = MaxDate;

            if (DefaultDate == null)
            {
                if (DateTime.Today < MinDate) dtaData.Value = MinDate;
                if (DateTime.Today > MaxDate) dtaData.Value = MaxDate;
            }
            else
            {
                dtaData.Value = DefaultDate.HasValue ? DefaultDate.Value : DateTime.Today;
            }
            lblCaption.Text = Message;
            this.Text = Title;

        }

        private void lblCaption_Click(object sender, EventArgs e)
        {

        }

        private void btnOggi_Click(object sender, EventArgs e)
        {
            try
            {
                dtaData.Value = DateTime.Today.Date;

            }
            catch (Exception)
            {
                dtaData.Value = Program.configFile.InizioStagione;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dtaData.Value = DateTime.Today.AddDays(1).Date;
            }
            catch (Exception)
            {
                dtaData.Value = Program.configFile.InizioStagione;
            }
        }
    }
}

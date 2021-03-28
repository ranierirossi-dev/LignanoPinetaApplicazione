using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa
{
    public partial class NumericSpiaggia : UserControl
    {
        #region eventi personalizzati
        public event EventHandler ValueChanged;
        #endregion

        public int MinValue { get; set; }
        public int MaxValue { get; set; }
        public int Step { get; set; }
        public DateTime FineStagione { get; set; }


        private int mValore;
        public int Value
        {
            get
            { 
                return mValore; 
            }
            set
            {
                mValore = value;
                lblNumeroGiorni.Text = Value.ToString();
                if (ValueChanged != null)
                    ValueChanged(this, EventArgs.Empty);
            }
        }

        public NumericSpiaggia()
        {
            InitializeComponent();
        }

        private void NumericSpiaggia_Load(object sender, EventArgs e)
        {

        }

        private void btnGiorniDown_Click(object sender, EventArgs e)
        {
            if ((Value - Step) >= MinValue)
                Value -= Step;
            else
                Value = MinValue;
        }

        private void Btn1Click(object sender, EventArgs e)
        {
            Value = 1;
        }

        private void Btn7Click(object sender, EventArgs e)
        {
            Value = (MaxValue <= 7) ? MaxValue : 7;
        }

        private void Btn14Click(object sender, EventArgs e)
        {
            Value = MaxValue <=14 ? MaxValue : 14;
        }

        private void BtnGiorniUpClick(object sender, EventArgs e)
        {
            if ((Value + Step) <= MaxValue)
                Value += Step;
            else
                Value = MaxValue;
        }

        private void BtnMinClick(object sender, EventArgs e)
        {
            Value = MinValue;
        }

        private void BtnMaxClick(object sender, EventArgs e)
        {
            
            Value = MaxValue;
        }

        private void Button1Click(object sender, EventArgs e)
        {
            Value = MaxValue;
        }
    }
}

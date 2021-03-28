using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Mappa;

namespace Cassa
{
    public partial class GridPosto : UserControl
    {
        private bool selezionato;
        public bool Selezionato { get { return selezionato; } set { selezionato = value; this.BorderStyle = Selezionato ? System.Windows.Forms.BorderStyle.FixedSingle : System.Windows.Forms.BorderStyle.None; } }
        
        public enum StatoPagamento
        { 
            Indefinito,
            CompletamentePagato,
            ParzialmentePagato,
            NonPagato
        }
        public Color ColoreCompletamentePagato { get; set; }
        public Color ColoreParzialmentePagato { get; set; }
        public Color ColoreNonPagato { get; set; }
        public Color ColoreOccupato { get; set; }
        public Color ColoreLibero { get; set; }

        private Convenzione convenzione;
        public Convenzione Convenzione{ get { return convenzione;} set {convenzione=value; DisegnaControllo(); } }

        Posto posto;
        public Posto Posto { get { return posto;} set { posto=value; DisegnaControllo(); } }

        private bool occupato;
        public bool Occupato { get { return occupato; } set { occupato = value; DisegnaControllo(); } }

        StatoPagamento pagamento = StatoPagamento.Indefinito;
        public StatoPagamento Pagamento 
        { 
            get
            { return pagamento; } 
            set 
            {
                pagamento = value;
                DisegnaControllo();
            } 
        }

        private void DisegnaControllo()
        {
            if (Posto!=null)
                Item4.Text = Posto.Insegna;






            if (Convenzione != null)
            {
                Item4.BackColor = occupato ? Convenzione.Colore : ColoreLibero;
            }
            else
            {
                Item4.BackColor = Occupato ? ColoreOccupato : ColoreLibero;
            }
            
            
            
            switch (Pagamento)
            {
                case StatoPagamento.Indefinito:
                    Item2.BackColor = occupato ? ColoreOccupato : ColoreLibero;
                    break;
                case StatoPagamento.CompletamentePagato:
                    Item2.BackColor = occupato ? ColoreCompletamentePagato : ColoreLibero;
                    break;
                case StatoPagamento.ParzialmentePagato:
                    Item2.BackColor = occupato ? ColoreParzialmentePagato : ColoreLibero;
                    break;
                case StatoPagamento.NonPagato:
                    Item2.BackColor = occupato ? ColoreNonPagato : ColoreLibero;
                    break;
                default:
                    Item2.BackColor = occupato ? ColoreOccupato : ColoreLibero;
                    break;
            }
        }

        public Label Item1 { get { return lblItem1; } set { lblItem1 = value; } }
        public Label Item2 { get { return lblItem2; } set { lblItem2 = value; } }
        public Label Item3 { get { return lblItem3; } set { lblItem3 = value; } }
        public Label Item4 { get { return lblItem4; } set { lblItem4 = value; } }

        public event EventHandler<PostoEventArgs> Item1Clicked;
        public event EventHandler<PostoEventArgs> Item2Clicked;
        public event EventHandler<PostoEventArgs> Item3Clicked;
        public event EventHandler<PostoEventArgs> Item4Clicked;
        public event EventHandler<PostoEventArgs> Item1MouseMove;
        public event EventHandler<PostoEventArgs> Item2MouseMove;
        public event EventHandler<PostoEventArgs> Item3MouseMove;
        public event EventHandler<PostoEventArgs> Item4MouseMove;

        public event EventHandler<PostoEventArgs> Item1DblClicked;
        public event EventHandler<PostoEventArgs> Item2DblClicked;
        public event EventHandler<PostoEventArgs> Item3DblClicked;
        public event EventHandler<PostoEventArgs> Item4DblClicked;

        public class PostoEventArgs : EventArgs
        {
            public Label Item { get; set; }
            public Posto Posto { get; set; }
        }

        public void ActivateItem1(Color colore)
        {
            Item1.BackColor=colore;
        }
        public void ActivateItem2(Color colore)
        {
            Item2.BackColor = colore;
        }
        public void ActivateItem3(Color colore)
        {
            Item3.BackColor=colore;
        }
        public void DeactivateItem1()
        {
            Item1.BackColor=ColoreLibero;
        }
        public void DeactivateItem2()
        {
            Item2.BackColor = ColoreLibero;
        }
        public void DeactivateItem3()
        {
            Item3.BackColor = ColoreLibero;
        }

        public GridPosto()
        {
            InitializeComponent();
            ColoreCompletamentePagato = Color.LightGreen;
            ColoreParzialmentePagato = Color.Yellow;
            ColoreNonPagato = Color.Red;
            ColoreOccupato = Color.Tomato;
            ColoreLibero = Color.White;
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        private void LblItemClick(object sender, EventArgs e)
        {
            switch ((sender as Label).Name.ToLower())
            {
                case "lblitem1":
                    if (Item1Clicked != null)
                        Item1Clicked(this, new PostoEventArgs() { Item=lblItem1, Posto=this.Posto });
                    break;
                case "lblitem2":
                    if (Item2Clicked != null)
                        Item2Clicked(this, new PostoEventArgs() { Item = lblItem2, Posto = this.Posto });
                    break;
                case "lblitem3":
                    if (Item3Clicked != null)
                        Item3Clicked(this, new PostoEventArgs() { Item = lblItem3, Posto = this.Posto });
                    break;
                case "lblitem4":
                    if (Item4Clicked != null)
                        Item4Clicked(this, new PostoEventArgs() { Item = lblItem4, Posto = this.Posto });
                    break;
                default:
                    break;
            }

        }
        private void LblItemDblClick(object sender, MouseEventArgs e)
        {
            switch ((sender as Label).Name.ToLower())
            {
                case "lblitem1":
                    if (Item1DblClicked != null)
                        Item1DblClicked(this, new PostoEventArgs() { Item = lblItem1, Posto = this.Posto });
                    break;
                case "lblitem2":
                    if (Item2DblClicked != null)
                        Item2DblClicked(this, new PostoEventArgs() { Item = lblItem2, Posto = this.Posto });
                    break;
                case "lblitem3":
                    if (Item3DblClicked != null)
                        Item3DblClicked(this, new PostoEventArgs() { Item = lblItem3, Posto = this.Posto });
                    break;
                case "lblitem4":
                    if (Item4DblClicked != null)
                        Item4DblClicked(this, new PostoEventArgs() { Item = lblItem4, Posto = this.Posto });
                    break;
                default:
                    break;
            }

        }

        private void LblItemMouseMove(object sender, MouseEventArgs e)
        {
            switch ((sender as Label).Name.ToLower())
            {
                case "lblitem1":
                    if (Item1MouseMove != null)
                        Item1MouseMove(this, new PostoEventArgs() { Item = lblItem1, Posto = this.Posto });
                    break;
                case "lblitem2":
                    if (Item2MouseMove != null)
                        Item2MouseMove(this, new PostoEventArgs() { Item = lblItem2, Posto = this.Posto });
                    break;
                case "lblitem3":
                    if (Item3MouseMove != null)
                        Item3MouseMove(this, new PostoEventArgs() { Item = lblItem3, Posto = this.Posto });
                    break;
                case "lblitem4":
                    if (Item4MouseMove != null)
                        Item4MouseMove(this, new PostoEventArgs() { Item = lblItem4, Posto = this.Posto });
                    break;
                default:
                    break;
            }
        }
    }
}

using System;
using System.Linq;
using System.Windows.Forms;
using Repository.Anagrafiche;

namespace LisaGest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Repository.ManagerArchivi.Anagrafiche a = new Repository.ManagerArchivi.Anagrafiche();

            Operatore o = new Operatore();
            o.Nominativo = "Ranieri";
            o.Password = "rossi";
            a.Save(o);
        }
    }
}

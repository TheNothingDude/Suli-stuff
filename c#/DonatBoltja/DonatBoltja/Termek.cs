using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DonatBoltja
{
    public partial class Termek : UserControl
    {
        public Termek()
        {
            InitializeComponent();
        }

        public string TermekAra { get { return termekAr.Text; } set { termekAr.Text = value; } }
        public string TermekNeve {  get { return termekNev.Text;} set { termekNev.Text = value;} }

        public int Sum
        {
            get
            {
                int ar = int.Parse(termekAr.Text.Substring(0, termekAr.Text.IndexOf(' ')));
                return ar * int.Parse(TermekDarab.Text);    
            }
        }
        private void buttonMinus_Click(object sender, EventArgs e)
        {
            if (int.Parse(TermekDarab.Text) - 1 < 0)
            {
                return;
            }
            TermekDarab.Text = (int.Parse(TermekDarab.Text)-1).ToString();
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            TermekDarab.Text = (int.Parse(TermekDarab.Text) + 1).ToString();
        }
    }
}

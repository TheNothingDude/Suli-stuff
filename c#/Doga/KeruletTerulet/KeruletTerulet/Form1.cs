using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KeruletTerulet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox1.Text == string.Empty)
                return;
            try
            {
                if(int.Parse(textBox1.Text) < 0) throw new Exception("A negyzet oldala nagyobbnak kell lennie mint 0!");
                labelErr.Visible = false;
                label3.Text = (4 * int.Parse(textBox1.Text)).ToString() + " cm";
                label3.Visible = true;
                label5.Text = (Math.Pow(double.Parse(textBox1.Text), 2)).ToString() + " cm^2";
                label5.Visible = true;
            }
            catch (Exception ex)
            {
                {
                    labelErr.Text = ex.Message;
                    labelErr.Visible = true;
                }
            }
          
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Derekszog
{
    public partial class Form1 : Form
    {
        bool Counting = false;
        public Form1()
        {
           InitializeComponent();
        }

        private double InputConverter(string input)
        {
            if(input == string.Empty)
            {
                return 0;
            }
            double num = 0;
            try
            {
                num = Convert.ToDouble(input);
                if(num < 0)
                {
                    throw new Exception("Haromszog oldala csak pozitiv lehet");
                }
            }catch(Exception ex) {

                MessageBox.Show(ex.Message);
            }
            return num;
        }
        private void Count(object sender, EventArgs e)
        {
            if((sender as TextBox).Text == string.Empty)
                    return;

            if (textBoxA.Text == string.Empty && 
                textBoxB.Text == string.Empty && 
                textBoxC.Text == string.Empty)
            {
                Counting = false;
                return;
            }
            if (textBoxA.Text != string.Empty &&
               textBoxB.Text != string.Empty &&
               textBoxC.Text != string.Empty)
            {
                Counting = false;
                return;
            }
            Calc();
        }
        public void Calc()
        {
            double a = InputConverter(textBoxA.Text);
            double b = InputConverter(textBoxB.Text);
            double c = InputConverter(textBoxC.Text);

            if (a != 0 && b != 0)
            {
                c = Math.Round(Math.Sqrt(a * a + b * b), 4);
                textBoxC.Text = c.ToString();
            }
            else if (b != 0 && c != 0)
            {
                a = Math.Round(Math.Sqrt(c * c - b * b), 4);
                textBoxA.Text = a.ToString();
            }
            else if (a != 0 && c != 0)
            {
                b = Math.Round(Math.Sqrt(c * c - a * a), 4);
                textBoxB.Text = b.ToString();
            }
        }
        

        private void Count2(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Calc();
            }
        }
    }
}

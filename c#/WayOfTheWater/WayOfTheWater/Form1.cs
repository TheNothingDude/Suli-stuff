using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WayOfTheWater
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ChangeState(object sender, EventArgs e)
        {
            if(numericUpDown1.Value < 0)
            {
                HalmazLabel.Text = "Szilard";
                HalmazLabel.ForeColor = Color.DarkBlue;
            }
            else if(numericUpDown1.Value > 100)
            {
                HalmazLabel.Text = "Legnamu";
                HalmazLabel.ForeColor= Color.Pink;
            }
            else
            {
                HalmazLabel.Text = "Folyekony";
                HalmazLabel.ForeColor = Color.LightBlue;    
            }
        }

        private void KorButton_Click(object sender, EventArgs e)
        {
            KeruletLabel.Text = "Kerulet: ";
            TeruletLabel.Text = "Terulet: ";
            Kerulet.Text = $"{(double)(2 * numericUpDown2.Value) * Math.PI} cm";
            Terulet.Text = $"{(double)(numericUpDown2.Value * numericUpDown2.Value) * Math.PI} cm^2";

        }

        private void GombButton_Click(object sender, EventArgs e)
        {
            KeruletLabel.Text = "Felszin: ";
            TeruletLabel.Text = "Terfogat: ";
            Kerulet.Text = $"{(double)(4 * numericUpDown2.Value * numericUpDown2.Value) * Math.PI} cm^2";
            Terulet.Text = $"{(double)((4 * Math.Pow(Convert.ToDouble(numericUpDown2.Value), 3)) * Math.PI)/3} cm^3";
        }

        private void JegyToString(object sender, EventArgs e)
        {
            StringJegy.Visible = true;
            switch (Jegy.Value)
            {
                case 1:
                    StringJegy.Text = "elegtelen"; break;
                case 2:
                    StringJegy.Text = "elegseges"; break ;
                case 3:
                    StringJegy.Text = "Kozepes"; break ;
                case 4:
                    StringJegy.Text = "Jo"; break ;
                case 5:
                    StringJegy.Text = "Jeles"; break ;
            }
        }

        private void PonthatarDisplay(object sender, EventArgs e)
        {
            switch (numericUpDown3.Value)
            {
                case 1:
                    textBoxMin.Text = (0).ToString(); textBoxMax.Text = (50).ToString();  break;
                case 2:
                    textBoxMin.Text = (51).ToString(); textBoxMax.Text = (65).ToString(); break;
                case 3:
                    textBoxMin.Text = (66).ToString(); textBoxMax.Text = (75).ToString() ; break;
                case 4:
                    textBoxMin.Text = (76).ToString(); textBoxMax.Text = (85).ToString() ; break;
                case 5:
                    textBoxMin.Text = (86).ToString(); textBoxMax.Text = (100).ToString(); break;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ForLoop_Click(object sender, EventArgs e)
        {
            long sum = long.Parse(numericUpDownFakt.Value.ToString());
            for (decimal i = numericUpDownFakt.Value-1; i > 1; i-=1)
            {
                sum *= long.Parse(i.ToString());
            }
            textBoxSum.Text = sum.ToString();
        }

        private void WhileLoop_Click(object sender, EventArgs e)
        {
            decimal sum = numericUpDownFakt.Value;
            decimal i = numericUpDownFakt.Value-1;
            while (i > 1)
            {
                sum *= i;
                i--;
            }
            textBoxSum.Text = sum.ToString();
        }
    }
}

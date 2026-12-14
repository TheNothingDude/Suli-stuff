using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hatvany
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                labelErr.Visible = false;
                labelSolv.Text = $"A {textBox2.Text}^{textBox1.Text} hatvanyozas eredmenye: " +
                                 $"{Math.Pow(int.Parse(textBox2.Text), int.Parse(textBox1.Text))}";
                labelSolv.Visible = true;
            }catch (Exception ex)
            {
                labelErr.Visible = true;    
                labelErr.Text = ex.Message;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Position_my_form_pls
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void PanelResize()
        {
            panel1.Width = this.ClientSize.Width / 2;
            panel1.Height = this.ClientSize.Height / 2;
            panel1.Location = new Point((this.ClientSize.Width - panel1.Width) / 2, (this.ClientSize.Height - panel1.Height) / 2);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
           PanelResize();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Left = 0;
            this.Top = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Left = Screen.PrimaryScreen.Bounds.Width - this.Width;
            this.Top = Screen.PrimaryScreen.Bounds.Height-this.Height;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Left = 0;
            this.Top = Screen.PrimaryScreen.Bounds.Height - this.Height;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Left = Screen.PrimaryScreen.Bounds.Width - this.Width;
            this.Top = 0;
        }

        private void TrackPos(object sender, MouseEventArgs e)
        {

          
                this.Text = $"{sender.GetType().Name} {e.X}:{e.Y}";
           
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            PanelResize();
        }


      
    }
}

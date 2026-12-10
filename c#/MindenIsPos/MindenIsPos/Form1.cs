using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MindenIsPos
{
    public partial class Form1 : Form
    {
        const int MINWIDTH = 400;
        const int MINHEIGHT = 400;
        int increase_size = 50;
        double increase_op = 0.2;
        const double MINOPACITY = 0.2;
        const int MOVE = 100;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSizeUp_Click(object sender, EventArgs e)
        {
            if ((sender as Button).Text == "Csokkent")
            {
                if (increase_size > 0)
                    increase_size *= -1;
            }
            else
            {
                if (increase_size < 0)
                    increase_size *= -1;
            }


            if (this.Width + increase_size > Screen.PrimaryScreen.Bounds.Width && this.Height + increase_size > Screen.PrimaryScreen.Bounds.Height ||
                this.Width + increase_size < MINWIDTH && this.Height + increase_size < MINHEIGHT)
            {
                (sender as Button).Enabled = false;
                return;
            }
            this.Width += increase_size;
            this.Height += increase_size;
            buttonSizeDown.Enabled = true;
        }

        private void buttonOpUp_Click(object sender, EventArgs e)
        {
            if (((sender as Button).Text == "Csokkent") && increase_op > 0)
            {
               increase_op *= -1;
            }
            else if ((sender as Button).Text != "Csokkent")
            {
                increase_op = Math.Abs(increase_op);
            }

            if(this.Opacity + increase_op < MINOPACITY)
            {
                (sender as Button).Enabled = false;
                return;
            }
            this.Opacity += increase_op;
            buttonOpDown.Enabled = true;
        }
        private void UpdateButtons()
        {
            // Feltételezve, hogy a gombjaid neve: btnFel, btnLe, btnBal, btnJobb
            // Ha az ablak a következő lépéssel kimenne, letiltjuk a gombot, különben engedélyezzük
            button2.Enabled = (this.Location.Y - MOVE >= 0);
            button6.Enabled = (this.Location.Y + MOVE <= Screen.PrimaryScreen.WorkingArea.Height - this.Height);
            btnBal.Enabled = (this.Location.X - MOVE >= 0);
            btnJobb.Enabled = (this.Location.X + MOVE <= Screen.PrimaryScreen.WorkingArea.Width - this.Width);
        }
        private void MoveBox(object sender, EventArgs e)
        {
            switch((sender as Button).Text)
            {
                case "Kozep":
                    this.Location = new Point((Screen.PrimaryScreen.Bounds.Width - this.Width) / 2, 
                        (Screen.PrimaryScreen.Bounds.Height - this.Height) / 2);
                    break;
                case "Fel":
                    CheckButton((sender as Button));
                    Location = new Point(this.Location.X, this.Location.Y - MOVE);
                    break;
                case "Le":
                    CheckButton((sender as Button));
                    Location = new Point(this.Location.X, this.Location.Y + MOVE);
                    break;
            }
        }
    }
}

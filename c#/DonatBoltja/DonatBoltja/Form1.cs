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
    public partial class Form1 : Form
    {
        Termek[] ts;
        static string[] names = new string[15] { "kenyer (1kg)", "sajt (1db)", "liszt (1kg)", "csoki", "csipsz", "Kethup", 
                                                 "Paradicsom (1kg)", "alma (1kg)", "turo rudi", "Parizsi", "Csirke Comb (1kg)", 
                                                 "Viz", "Kave", "Paprika", "Kakaos Csiga" };
        static int[] prices = new int[15] { 800, 567, 600, 450, 400, 1200, 1450, 200, 400, 241, 50, 353, 356,1345, 2500};
        Button fiz;
        public Form1()
        {
            ts = new Termek[15];
            for (int i = 0; i < ts.Length; i++)
            {
                Termek t = new Termek();
                t.Name = $"label{i}";
                t.Location = new System.Drawing.Point(10, i*43+5);
                t.TermekNeve = $"{names[i]}";
                t.TermekAra = $"{prices[i]} Ft";
                t.Size = new System.Drawing.Size(640, 53);
                ts[i] = t;
                Controls.Add(ts[i]);
            }
            fiz = new Button();
            fiz.Name = "fizetes";
            fiz.Text = "Pay";
            fiz.Location = new Point(50,680);
            fiz.Size = new Size(100, 40);
            fiz.Font = new Font(fiz.Font.FontFamily, 16, FontStyle.Bold);
            fiz.TextAlign = ContentAlignment.MiddleLeft;
            fiz.Click += CountSum;
            Controls.Add(fiz);
            InitializeComponent();
        }

        private void Cimletezo(int sum)
        {
           int rounded = 0;
           switch(sum%5)
            {
                case 0: rounded = sum; break;
                case 1: rounded = sum - 1; break;
                case 2: rounded = sum - 2; break;
                case 3: rounded = sum + 2; break;
                case 4: rounded = sum + 1; break;
            }
            int[] cimletek = new int[]
            {
                20000, 10000, 5000, 2000, 1000, 500, 200, 100, 50, 20, 10, 5
            };
            foreach(int i in cimletek)
            {
                int db = rounded / i;
                if(db != 0)
                {
                    dataGridView1.Rows.Add(i, db);
                }
                rounded = rounded % i;
            }
        }
        public void CountSum(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (Termek t in ts)
            {
                sum += t.Sum;
            }
            labelSum.Text = $"Vegosszeg: \n {sum.ToString()} Ft";
            labelSum.Visible = true;
            Cimletezo(sum);
        }

    }
}

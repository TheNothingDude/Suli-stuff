using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tomboles
{
    public partial class Form1 : Form
    {
        static Random rnd = new Random();
        int[] arr;
        public Form1()
        {
            InitializeComponent();
            arr = new int[19];
            for(int i = 0; i < arr.Length; i++)
            {
                arr[i] = rnd.Next(-60, 20);
            }
            listBox1.DataSource = arr;
          
        }

        private int Count(int x)
        {
            int c = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (x == arr[i])
                    c++;
            }
            return c;
        }
        private bool Contains(int x)
        {
            foreach (int i in arr)
            {
                if(i == x)
                    return true;
            }
            return false;
        }
        private int Sum()
        {
            int sum = 0;
            foreach (int i in arr)
            {
                sum += i;
            }
            return sum;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            label5.Text = Contains(((int)numericUpDown1.Value)) ? "Igaz" : "Hamis";
            label5.Visible = true;
            label6.Text = Count(((int)numericUpDown1.Value)).ToString();
            label6.Visible = true;
            label7.Text = (Sum()/arr.Length) > (((int)numericUpDown1.Value)) ? "Igaz" : "Hamis";
            label7.Visible = true;
            
        }
    }
}

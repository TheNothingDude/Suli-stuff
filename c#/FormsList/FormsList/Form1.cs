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

namespace FormsList
{
    public partial class Form1 : Form
    {
        static Random random = new Random();
        List<byte> list;
        public Form1()
        {
            InitializeComponent();
            list = new List<byte>();
            comboBox1.DataSource = new BindingList<byte>(list);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonFill_Click(object sender, EventArgs e)
        {
            list.Clear();
            for(int i = 0; i < 20; i++)
            {
                list.Add((byte)random.Next(1,51));
            }
            buttonCount_Click(sender, e);
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            listBox1.DataSource = new BindingList<byte>(list);
        }

        private void buttonCount_Click(object sender, EventArgs e)
        {
            textBox1.Text = list.Max().ToString();
            textBox2.Text = list.Min().ToString();
            int sum = 0;
            for(int i = 0;i < list.Count; i++)
            {
                sum += list[i];
            }
            textBox3.Text = ((double)sum / list.Count).ToString();

        }

        private void ConatinsNum(object sender, EventArgs e)
        {
            if(textBoxInput.Text.Trim() == "")
            {
                return;
            }
            labelContains.Text = list.Contains(byte.Parse(textBoxInput.Text)).ToString();
        }

        private void SortAsc(object sender, EventArgs e)
        {
            list.Sort();
            buttonShow_Click(sender, e);
        }

        private void SorsDesc(object sender, EventArgs e)
        {
            list = list.OrderByDescending(b => b).ToList();
            buttonShow_Click(sender, e);
        }

        private void buttonBogo_Click(object sender, EventArgs e)
        {
            while (!IsSorted())
            {
                list = list.OrderBy(x => Guid.NewGuid()).ToList();
                buttonShow_Click((object)sender, e);
            }
        }
        private bool IsSorted()
        {
            for(int i = 0; i < list.Count; i++)
            {
                if (list[i] > list[i + 1])
                    return false;
            }
            return true;
        }

        private void buttonSleep_Click(object sender, EventArgs e)
        {
            List<Thread> threads = new List<Thread>();
            List<byte> sorted = new List<byte>();
            for (int i = 0; i < list.Count; i++)
            {
                byte curr = list[i];
                var thread = new Thread(() =>
                {
                    Thread.Sleep(curr * 500);
                    sorted.Add(curr);
                });
                threads.Add(thread);
                thread.Start();

            }
            foreach (Thread thread in threads)
            {   
                thread.Join();
                listBox1.DataSource = new BindingList<byte>(sorted);
            }
        }

    }
}

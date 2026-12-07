<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UjBolt
{

    public partial class Form1 : Form
    {
        List<Item> items = new List<Item>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Label[] labels = this.Controls.OfType<Label>().OrderBy(b => b.TabIndex).Take(45).ToArray();
            Button[] buttons = this.Controls.OfType<Button>().OrderBy(b => b.TabIndex).Take(30).ToArray();
            for(int i = 0; i < labels.Length-1; i += 3)
            {
              Item item = new Item();
              item.name = labels[i];
              item.ar = labels[i + 1];
              item.db = labels[i + 2];
              items.Add(item);
            }
            for (int i = 0; i < buttons.Length; i += 2)
            {
                items[i / 2].plus = buttons[i];
                items[(i / 2)].minus = buttons[i + 1];
            }
        }
    



        private int RoundToTen(int sum)
        {
            return ((int)Math.Round(sum/ 10.0)) * 10;
        }
        private KeyValuePair<int,int>[] SplitNum(int sum)
        {
            Dictionary<int, int> numsAndQty = new Dictionary<int, int>() { [20000] = 0, [10000] = 0, [5000] = 0, [2000] = 0, [1000] = 0, [500] = 0, [100] = 0};

            foreach (KeyValuePair<int, int> num in numsAndQty.ToArray())
            {
                while (sum >= num.Key)
                {
                    sum -= num.Key;
                    numsAndQty[num.Key]++;
                }
            }
            return numsAndQty.ToArray();
        }
        private void ButtonPay_Click(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (Item item in items)
            {
                sum += int.Parse(item.ar.Text.Split(' ')[0]) * int.Parse(item.db.Text.Split(' ')[0]);
            }
            labelSum.Text = $"Sum: {sum.ToString()} Ft";
            sum = RoundToTen(sum);
            Console.WriteLine(sum);
            KeyValuePair<int,int>[] data = SplitNum(sum);
            Label[] qtys = panelCount.Controls.OfType<Label>().OrderBy(b => b.TabIndex).ToArray(); 
            for(int i = 0; i < qtys.Length; i++)
            {
                qtys[i].Text = $"{data[i].Value} db";
            }
            
        }

        private void Plus(object sender, EventArgs e)
        {
            foreach (Item item in items)
            {
                if(item.plus == sender)
                {
                   item.db.Text = (int.Parse(item.db.Text.Split(' ')[0]) + 1).ToString() + " db";
                }
            }
        }

        private void Minux(object sender, EventArgs e)
        {
            foreach (Item item in items)
            {
                if (item.minus == sender)
                {
                   
                    int db = int.Parse(item.db.Text.Split(' ')[0]) - 1;
                    if(db < 0)
                    {
                        return;
                    }
                    item.db.Text = (db.ToString() + " db");
                }
            }
        }
    }
    public class Item
    {
        public Label name;
        public Label ar;
        public Button plus;
        public Button minus;
        public Label db;
    }
}
=======
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UjBolt
{

    public partial class Form1 : Form
    {
        List<Item> items = new List<Item>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Label[] labels = this.Controls.OfType<Label>().OrderBy(b => b.TabIndex).Take(45).ToArray();
            Button[] buttons = this.Controls.OfType<Button>().OrderBy(b => b.TabIndex).Take(30).ToArray();
            for(int i = 0; i < labels.Length-1; i += 3)
            {
              Item item = new Item();
              item.name = labels[i];
              item.ar = labels[i + 1];
              item.db = labels[i + 2];
              items.Add(item);
            }
            for (int i = 0; i < buttons.Length; i += 2)
            {
                items[i / 2].plus = buttons[i];
                items[(i / 2)].minus = buttons[i + 1];
            }
        }
    



        private int RoundToTen(int sum)
        {
            return ((int)Math.Round(sum/ 10.0)) * 10;
        }
        private KeyValuePair<int,int>[] SplitNum(int sum)
        {
            Dictionary<int, int> numsAndQty = new Dictionary<int, int>() { [20000] = 0, [10000] = 0, [5000] = 0, [2000] = 0, [1000] = 0, [500] = 0, [100] = 0};

            foreach (KeyValuePair<int, int> num in numsAndQty.ToArray())
            {
                while (sum >= num.Key)
                {
                    sum -= num.Key;
                    numsAndQty[num.Key]++;
                }
            }
            return numsAndQty.ToArray();
        }
        private void ButtonPay_Click(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (Item item in items)
            {
                sum += int.Parse(item.ar.Text.Split(' ')[0]) * int.Parse(item.db.Text.Split(' ')[0]);
            }
            labelSum.Text = $"Sum: {sum.ToString()} Ft";
            sum = RoundToTen(sum);
            Console.WriteLine(sum);
            KeyValuePair<int,int>[] data = SplitNum(sum);
            Label[] qtys = panelCount.Controls.OfType<Label>().OrderBy(b => b.TabIndex).ToArray(); 
            for(int i = 0; i < qtys.Length; i++)
            {
                qtys[i].Text = $"{data[i].Value} db";
            }
            
        }

        private void Plus(object sender, EventArgs e)
        {
            foreach (Item item in items)
            {
                if(item.plus == sender)
                {
                   item.db.Text = (int.Parse(item.db.Text.Split(' ')[0]) + 1).ToString() + " db";
                }
            }
        }

        private void Minux(object sender, EventArgs e)
        {
            foreach (Item item in items)
            {
                if (item.minus == sender)
                {
                   
                    int db = int.Parse(item.db.Text.Split(' ')[0]) - 1;
                    if(db < 0)
                    {
                        return;
                    }
                    item.db.Text = (db.ToString() + " db");
                }
            }
        }
    }
    public class Item
    {
        public Label name;
        public Label ar;
        public Button plus;
        public Button minus;
        public Label db;
    }
}
>>>>>>> d3bf2e96ff7ec31442dbce7aba8b0ccdeb290097

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Calculator : Form
    {
        bool completed = false;
        public Calculator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Input(object sender, EventArgs e)
        {
        
            if(completed)
            {
                completed = false;
                textBox1.Text = string.Empty;
            }
            if (sender is Button)
            {
                textBox1.Text += ((Button)sender).Text;
            }

        }

        private void Del(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
        }

        private void Count(object sender, EventArgs e)
        {
            double result = 0;
            string kifejezes = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(kifejezes)) return;

            char[] ops = new char[] { '+', '-', '*', '/', '²', '%', '√' };
            string[] fgs = new string[] { "Sin(", "Cos(", "Tan(", "log("};

            bool negativ = false;
            if (kifejezes.StartsWith("-"))
            {
                negativ = true;
                kifejezes = kifejezes.Substring(1);
            }

            int op_index = kifejezes.IndexOfAny(ops);
            char op = op_index != -1 ? kifejezes[op_index] : ' ';

            string leftPart = op_index != -1 ? kifejezes.Substring(0, op_index) : kifejezes;

            string a_fg = string.Empty;
            foreach (string fg in fgs)
            {
                if (leftPart.StartsWith(fg))
                {
                    a_fg = fg;
                    leftPart = leftPart.Substring(fg.Length).TrimEnd(')');
                    break;
                }
            }

            double a = double.Parse(leftPart);
            if (negativ) a = -a;

            if (a_fg != string.Empty)
            {
                double radians = a * Math.PI / 180.0;
                switch (a_fg)
                {   
                    case "Sin(": a = Math.Sin(radians); textBox1.Text += ")"; break;
                    case "Cos(": a = Math.Cos(radians); textBox1.Text += ")"; break;
                    case "Tan(": a = Math.Tan(radians); textBox1.Text += ")"; break;
                    case "log(": a = Math.Log10(a); break;
                }
            }

            result = a;

            if (op != ' ')
            {
                switch (op)
                {
                    case '√': result = Math.Sqrt(a); a = Math.Sqrt(a); break;
                    case '²': result = a * a; a = a * a; break;
                }
                if (op_index + 1 < kifejezes.Length)
                {
                    double b = double.Parse(kifejezes.Substring(op_index + 1));
                    switch (op)
                    {
                        case '+': result = a + b; break;
                        case '-': result = a - b; break;
                        case '*': result = a * b; break;
                        case '/':
                            if (b == 0)
                            {
                                MessageBox.Show("Cannot divide by zero.");
                                return;
                            }
                            result = a / b;
                            break;
                        case '%': result = a % b; break;
                    }
                }
            }

            textBox1.Text += " = " + result;
            completed = true;

        }

        private void Szogfugveny(object sender, EventArgs e)
        {

            if (completed)
            {
                completed = false;
                textBox1.Text = string.Empty;
            }
            if (sender is Button)
                textBox1.Text += $"{((Button)sender).Text}(";
        }

        private void Delete(object sender, EventArgs e)
        {
            if(textBox1.Text.Length > 0) 
                textBox1.Text = textBox1.Text.Remove(textBox1.TextLength-1);
        }
    }
}

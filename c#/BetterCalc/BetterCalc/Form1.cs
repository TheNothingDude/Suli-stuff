namespace BetterCalc
{
    public partial class Form1 : Form
    {
        bool completed = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Input(object sender, EventArgs e)
        {
            string btnText = ((Button)sender).Text;
            if (completed)
            {
                textBox1.Text = string.Empty;
                completed = false;
            }

            if ("+-*/^√".Contains(btnText))
                textBox1.Text += " " + btnText + " ";

            else if("tancossin".Contains(btnText))
            {
                textBox1.Text += " " + btnText + " ";
            }

            else
                textBox1.Text += btnText;
        }

        private void Calc(object sender, EventArgs e)
        {
            double result = 0;
            List<string> split = textBox1.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            while (split.Count > 0)
            {
                Operations.ParseNext(split);
            }
            foreach (Operations op in Operations.ops)
            {
                if (op.Calculate() != null)
                    result = (double)op.Calculate();
            }

            textBox1.Text += $" = {result}";
            completed = true;
            Operations.ops.Clear();

        }

        private void Clear(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            completed = false;
        }
    }
}

using System.Data;

namespace Colors
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            numericUpDown1.Value = hScrollBarRed.Value;
            numericUpDown2.Value = hScrollBarGreen.Value;
            numericUpDown3.Value = hScrollBarBlue.Value;
            labelColor.Size = new Size(150, 150);
            vScrollBar1.Value = -150;
        }

        private void hScrollBarBlue_ValueChanged(object sender, EventArgs e)
        {
            labelColor.BackColor = Color.FromArgb(hScrollBarOp.Value ,hScrollBarRed.Value, hScrollBarGreen.Value, hScrollBarBlue.Value);
            Console.WriteLine(hScrollBarRed.Value);
            numericUpDown1.Value = hScrollBarRed.Value;
            numericUpDown2.Value = hScrollBarGreen.Value;
            numericUpDown3.Value = hScrollBarBlue.Value;
            numericUpDownOp.Value = hScrollBarOp.Value;
        }

        private void ChangeSize(object sender, EventArgs e)
        {
            labelColor.Size = new Size(Math.Abs(vScrollBar1.Value), Math.Abs(vScrollBar1.Value));
        }
        private void ValueChanged(object sender, EventArgs e)
        {
            switch (sender)
            {
                case NumericUpDown nud when nud == numericUpDown1:
                    hScrollBarRed.Value = (int)numericUpDown1.Value;
                    hScrollBarBlue_ValueChanged(sender, e);
                    break;
                case NumericUpDown nud when nud == numericUpDown2:
                    hScrollBarGreen.Value = (int)numericUpDown2.Value;
                    hScrollBarBlue_ValueChanged(sender, e);
                    break;
                case NumericUpDown nud when nud == numericUpDown3:
                    hScrollBarBlue.Value = (int)numericUpDown3.Value;
                    hScrollBarBlue_ValueChanged(sender, e);
                    break;
                case NumericUpDown nud when nud == numericUpDownOp:
                    hScrollBarOp.Value = (int)numericUpDownOp.Value;
                    hScrollBarBlue_ValueChanged(sender, e);
                    break;
            }
        }
    }
}

namespace Colors
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void hScrollBarBlue_ValueChanged(object sender, EventArgs e)
        {
            labelColor.BackColor = Color.FromArgb(hScrollBarRed.Value, hScrollBarGreen.Value, hScrollBarBlue.Value);
        }

        private void ChangeSize(object sender, EventArgs e)
        {
            labelColor.Size = new Size(hScrollBar1.Value, hScrollBar1.Value);
        }
    }
}

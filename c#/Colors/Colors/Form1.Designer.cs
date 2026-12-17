namespace Colors
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelColor = new Label();
            hScrollBarRed = new HScrollBar();
            hScrollBarGreen = new HScrollBar();
            hScrollBarBlue = new HScrollBar();
            labelRed = new Label();
            labelGreen = new Label();
            labelBlue = new Label();
            label1 = new Label();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            numericUpDown3 = new NumericUpDown();
            numericUpDownOp = new NumericUpDown();
            labelOp = new Label();
            hScrollBarOp = new HScrollBar();
            vScrollBar1 = new VScrollBar();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownOp).BeginInit();
            SuspendLayout();
            // 
            // labelColor
            // 
            labelColor.BackColor = Color.Black;
            labelColor.Location = new Point(51, 40);
            labelColor.Margin = new Padding(5, 0, 5, 0);
            labelColor.Name = "labelColor";
            labelColor.Size = new Size(191, 191);
            labelColor.TabIndex = 0;
            // 
            // hScrollBarRed
            // 
            hScrollBarRed.LargeChange = 1;
            hScrollBarRed.Location = new Point(14, 391);
            hScrollBarRed.Maximum = 255;
            hScrollBarRed.Name = "hScrollBarRed";
            hScrollBarRed.Size = new Size(128, 26);
            hScrollBarRed.TabIndex = 1;
            hScrollBarRed.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // hScrollBarGreen
            // 
            hScrollBarGreen.LargeChange = 1;
            hScrollBarGreen.Location = new Point(171, 391);
            hScrollBarGreen.Maximum = 255;
            hScrollBarGreen.Name = "hScrollBarGreen";
            hScrollBarGreen.Size = new Size(128, 26);
            hScrollBarGreen.TabIndex = 2;
            hScrollBarGreen.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // hScrollBarBlue
            // 
            hScrollBarBlue.LargeChange = 1;
            hScrollBarBlue.Location = new Point(313, 391);
            hScrollBarBlue.Maximum = 255;
            hScrollBarBlue.Name = "hScrollBarBlue";
            hScrollBarBlue.Size = new Size(128, 26);
            hScrollBarBlue.TabIndex = 3;
            hScrollBarBlue.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // labelRed
            // 
            labelRed.AutoSize = true;
            labelRed.Location = new Point(35, 366);
            labelRed.Name = "labelRed";
            labelRed.Size = new Size(43, 25);
            labelRed.TabIndex = 4;
            labelRed.Text = "Red";
            // 
            // labelGreen
            // 
            labelGreen.AutoSize = true;
            labelGreen.Location = new Point(201, 366);
            labelGreen.Name = "labelGreen";
            labelGreen.Size = new Size(63, 25);
            labelGreen.TabIndex = 5;
            labelGreen.Text = "Green";
            // 
            // labelBlue
            // 
            labelBlue.AutoSize = true;
            labelBlue.Location = new Point(341, 366);
            labelBlue.Name = "labelBlue";
            labelBlue.Size = new Size(49, 25);
            labelBlue.TabIndex = 6;
            labelBlue.Text = "Blue";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(520, 40);
            label1.Name = "label1";
            label1.Size = new Size(46, 25);
            label1.TabIndex = 8;
            label1.Text = "Size";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(51, 420);
            numericUpDown1.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(61, 32);
            numericUpDown1.TabIndex = 9;
            numericUpDown1.Value = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDown1.ValueChanged += ValueChanged;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(210, 420);
            numericUpDown2.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(68, 32);
            numericUpDown2.TabIndex = 10;
            numericUpDown2.Value = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDown2.ValueChanged += ValueChanged;
            // 
            // numericUpDown3
            // 
            numericUpDown3.Location = new Point(350, 420);
            numericUpDown3.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(58, 32);
            numericUpDown3.TabIndex = 11;
            numericUpDown3.Value = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDown3.ValueChanged += ValueChanged;
            // 
            // numericUpDownOp
            // 
            numericUpDownOp.Location = new Point(587, 420);
            numericUpDownOp.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDownOp.Name = "numericUpDownOp";
            numericUpDownOp.Size = new Size(58, 32);
            numericUpDownOp.TabIndex = 14;
            numericUpDownOp.Value = new decimal(new int[] { 255, 0, 0, 0 });
            numericUpDownOp.ValueChanged += ValueChanged;
            // 
            // labelOp
            // 
            labelOp.AutoSize = true;
            labelOp.Location = new Point(578, 366);
            labelOp.Name = "labelOp";
            labelOp.Size = new Size(76, 25);
            labelOp.TabIndex = 13;
            labelOp.Text = "Opacity";
            // 
            // hScrollBarOp
            // 
            hScrollBarOp.LargeChange = 1;
            hScrollBarOp.Location = new Point(550, 391);
            hScrollBarOp.Maximum = 255;
            hScrollBarOp.Name = "hScrollBarOp";
            hScrollBarOp.Size = new Size(128, 26);
            hScrollBarOp.TabIndex = 12;
            hScrollBarOp.Value = 255;
            hScrollBarOp.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // vScrollBar1
            // 
            vScrollBar1.LargeChange = 1;
            vScrollBar1.Location = new Point(533, 78);
            vScrollBar1.Maximum = -10;
            vScrollBar1.Minimum = -300;
            vScrollBar1.Name = "vScrollBar1";
            vScrollBar1.Size = new Size(21, 218);
            vScrollBar1.TabIndex = 15;
            vScrollBar1.Value = -10;
            vScrollBar1.ValueChanged += ChangeSize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(708, 455);
            Controls.Add(vScrollBar1);
            Controls.Add(numericUpDownOp);
            Controls.Add(labelOp);
            Controls.Add(hScrollBarOp);
            Controls.Add(numericUpDown3);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Controls.Add(label1);
            Controls.Add(labelBlue);
            Controls.Add(labelGreen);
            Controls.Add(labelRed);
            Controls.Add(hScrollBarBlue);
            Controls.Add(hScrollBarGreen);
            Controls.Add(hScrollBarRed);
            Controls.Add(labelColor);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownOp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelColor;
        private HScrollBar hScrollBarRed;
        private HScrollBar hScrollBarGreen;
        private HScrollBar hScrollBarBlue;
        private Label labelRed;
        private Label labelGreen;
        private Label labelBlue;
        private Label label1;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numericUpDownOp;
        private Label labelOp;
        private HScrollBar hScrollBarOp;
        private VScrollBar vScrollBar1;
    }
}

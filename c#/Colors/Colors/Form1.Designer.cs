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
            hScrollBar1 = new HScrollBar();
            label1 = new Label();
            SuspendLayout();
            // 
            // labelColor
            // 
            labelColor.BackColor = Color.Black;
            labelColor.Location = new Point(48, 21);
            labelColor.Margin = new Padding(5, 0, 5, 0);
            labelColor.Name = "labelColor";
            labelColor.Size = new Size(191, 191);
            labelColor.TabIndex = 0;
            // 
            // hScrollBarRed
            // 
            hScrollBarRed.Location = new Point(15, 329);
            hScrollBarRed.Maximum = 255;
            hScrollBarRed.Name = "hScrollBarRed";
            hScrollBarRed.Size = new Size(128, 26);
            hScrollBarRed.TabIndex = 1;
            hScrollBarRed.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // hScrollBarGreen
            // 
            hScrollBarGreen.Location = new Point(172, 329);
            hScrollBarGreen.Maximum = 255;
            hScrollBarGreen.Name = "hScrollBarGreen";
            hScrollBarGreen.Size = new Size(128, 26);
            hScrollBarGreen.TabIndex = 2;
            hScrollBarGreen.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // hScrollBarBlue
            // 
            hScrollBarBlue.Location = new Point(314, 329);
            hScrollBarBlue.Maximum = 255;
            hScrollBarBlue.Name = "hScrollBarBlue";
            hScrollBarBlue.Size = new Size(128, 26);
            hScrollBarBlue.TabIndex = 3;
            hScrollBarBlue.ValueChanged += hScrollBarBlue_ValueChanged;
            // 
            // labelRed
            // 
            labelRed.AutoSize = true;
            labelRed.Location = new Point(36, 304);
            labelRed.Name = "labelRed";
            labelRed.Size = new Size(43, 25);
            labelRed.TabIndex = 4;
            labelRed.Text = "Red";
            // 
            // labelGreen
            // 
            labelGreen.AutoSize = true;
            labelGreen.Location = new Point(202, 304);
            labelGreen.Name = "labelGreen";
            labelGreen.Size = new Size(63, 25);
            labelGreen.TabIndex = 5;
            labelGreen.Text = "Green";
            // 
            // labelBlue
            // 
            labelBlue.AutoSize = true;
            labelBlue.Location = new Point(342, 304);
            labelBlue.Name = "labelBlue";
            labelBlue.Size = new Size(49, 25);
            labelBlue.TabIndex = 6;
            labelBlue.Text = "Blue";
            // 
            // hScrollBar1
            // 
            hScrollBar1.Location = new Point(480, 56);
            hScrollBar1.Maximum = 300;
            hScrollBar1.Minimum = 10;
            hScrollBar1.Name = "hScrollBar1";
            hScrollBar1.Size = new Size(109, 24);
            hScrollBar1.TabIndex = 7;
            hScrollBar1.Value = 10;
            hScrollBar1.ValueChanged += ChangeSize;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(500, 21);
            label1.Name = "label1";
            label1.Size = new Size(46, 25);
            label1.TabIndex = 8;
            label1.Text = "Size";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 364);
            Controls.Add(label1);
            Controls.Add(hScrollBar1);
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
        private HScrollBar hScrollBar1;
        private Label label1;
    }
}

namespace WayOfTheWater
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.HalmazLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Fel1 = new System.Windows.Forms.GroupBox();
            this.GombButton = new System.Windows.Forms.Button();
            this.KorButton = new System.Windows.Forms.Button();
            this.Terulet = new System.Windows.Forms.TextBox();
            this.TeruletLabel = new System.Windows.Forms.Label();
            this.Kerulet = new System.Windows.Forms.TextBox();
            this.KeruletLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Jegy = new System.Windows.Forms.NumericUpDown();
            this.JegyLabel = new System.Windows.Forms.Label();
            this.StringJegy = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
            this.textBoxMin = new System.Windows.Forms.TextBox();
            this.textBoxMax = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.numericUpDownFakt = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.ForLoop = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.textBoxSum = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.WhileLoop = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.Fel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Jegy)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).BeginInit();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFakt)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.HalmazLabel);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.numericUpDown1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(20, 18);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox1.Size = new System.Drawing.Size(535, 275);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Fel 2";
            // 
            // HalmazLabel
            // 
            this.HalmazLabel.AutoSize = true;
            this.HalmazLabel.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.HalmazLabel.Location = new System.Drawing.Point(197, 89);
            this.HalmazLabel.Name = "HalmazLabel";
            this.HalmazLabel.Size = new System.Drawing.Size(86, 22);
            this.HalmazLabel.TabIndex = 4;
            this.HalmazLabel.Text = "folyekony";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 22);
            this.label3.TabIndex = 3;
            this.label3.Text = "Halmazallapot:";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(201, 43);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            276,
            0,
            0,
            -2147483648});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 27);
            this.numericUpDown1.TabIndex = 2;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.ChangeState);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(327, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(23, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "C";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Viz homerseklete: ";
            // 
            // Fel1
            // 
            this.Fel1.Controls.Add(this.GombButton);
            this.Fel1.Controls.Add(this.KorButton);
            this.Fel1.Controls.Add(this.Terulet);
            this.Fel1.Controls.Add(this.TeruletLabel);
            this.Fel1.Controls.Add(this.Kerulet);
            this.Fel1.Controls.Add(this.KeruletLabel);
            this.Fel1.Controls.Add(this.label6);
            this.Fel1.Controls.Add(this.numericUpDown2);
            this.Fel1.Controls.Add(this.label4);
            this.Fel1.Location = new System.Drawing.Point(583, 18);
            this.Fel1.Name = "Fel1";
            this.Fel1.Size = new System.Drawing.Size(475, 275);
            this.Fel1.TabIndex = 1;
            this.Fel1.TabStop = false;
            this.Fel1.Text = "Fel1";
            // 
            // GombButton
            // 
            this.GombButton.Location = new System.Drawing.Point(243, 216);
            this.GombButton.Name = "GombButton";
            this.GombButton.Size = new System.Drawing.Size(106, 39);
            this.GombButton.TabIndex = 11;
            this.GombButton.Text = "Gomb";
            this.GombButton.UseVisualStyleBackColor = true;
            this.GombButton.Click += new System.EventHandler(this.GombButton_Click);
            // 
            // KorButton
            // 
            this.KorButton.Location = new System.Drawing.Point(72, 216);
            this.KorButton.Name = "KorButton";
            this.KorButton.Size = new System.Drawing.Size(106, 39);
            this.KorButton.TabIndex = 10;
            this.KorButton.Text = "Kor";
            this.KorButton.UseVisualStyleBackColor = true;
            this.KorButton.Click += new System.EventHandler(this.KorButton_Click);
            // 
            // Terulet
            // 
            this.Terulet.Location = new System.Drawing.Point(229, 138);
            this.Terulet.Name = "Terulet";
            this.Terulet.Size = new System.Drawing.Size(132, 27);
            this.Terulet.TabIndex = 9;
            // 
            // TeruletLabel
            // 
            this.TeruletLabel.AutoSize = true;
            this.TeruletLabel.Location = new System.Drawing.Point(239, 113);
            this.TeruletLabel.Name = "TeruletLabel";
            this.TeruletLabel.Size = new System.Drawing.Size(110, 22);
            this.TeruletLabel.TabIndex = 8;
            this.TeruletLabel.Text = "Kor Terulet: ";
            // 
            // Kerulet
            // 
            this.Kerulet.Location = new System.Drawing.Point(72, 138);
            this.Kerulet.Name = "Kerulet";
            this.Kerulet.Size = new System.Drawing.Size(118, 27);
            this.Kerulet.TabIndex = 7;
            // 
            // KeruletLabel
            // 
            this.KeruletLabel.AutoSize = true;
            this.KeruletLabel.Location = new System.Drawing.Point(71, 113);
            this.KeruletLabel.Name = "KeruletLabel";
            this.KeruletLabel.Size = new System.Drawing.Size(107, 22);
            this.KeruletLabel.TabIndex = 6;
            this.KeruletLabel.Text = "Kor kerulet: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(225, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 22);
            this.label6.TabIndex = 4;
            this.label6.Text = "cm";
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(99, 43);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(120, 27);
            this.numericUpDown2.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(38, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 22);
            this.label4.TabIndex = 0;
            this.label4.Text = "sugar: ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.StringJegy);
            this.groupBox2.Controls.Add(this.JegyLabel);
            this.groupBox2.Controls.Add(this.Jegy);
            this.groupBox2.Location = new System.Drawing.Point(20, 317);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(535, 249);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "fel3";
            // 
            // Jegy
            // 
            this.Jegy.Location = new System.Drawing.Point(127, 61);
            this.Jegy.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.Jegy.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Jegy.Name = "Jegy";
            this.Jegy.Size = new System.Drawing.Size(120, 27);
            this.Jegy.TabIndex = 0;
            this.Jegy.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Jegy.ValueChanged += new System.EventHandler(this.JegyToString);
            // 
            // JegyLabel
            // 
            this.JegyLabel.AutoSize = true;
            this.JegyLabel.Location = new System.Drawing.Point(43, 61);
            this.JegyLabel.Name = "JegyLabel";
            this.JegyLabel.Size = new System.Drawing.Size(78, 22);
            this.JegyLabel.TabIndex = 1;
            this.JegyLabel.Text = "Jegyed: ";
            // 
            // StringJegy
            // 
            this.StringJegy.AutoSize = true;
            this.StringJegy.Location = new System.Drawing.Point(123, 125);
            this.StringJegy.Name = "StringJegy";
            this.StringJegy.Size = new System.Drawing.Size(0, 22);
            this.StringJegy.TabIndex = 2;
            this.StringJegy.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.textBoxMax);
            this.groupBox3.Controls.Add(this.textBoxMin);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.numericUpDown3);
            this.groupBox3.Location = new System.Drawing.Point(645, 339);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(413, 227);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "4fel";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 22);
            this.label5.TabIndex = 4;
            this.label5.Text = "Jegyed: ";
            // 
            // numericUpDown3
            // 
            this.numericUpDown3.Location = new System.Drawing.Point(100, 39);
            this.numericUpDown3.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDown3.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown3.Name = "numericUpDown3";
            this.numericUpDown3.Size = new System.Drawing.Size(120, 27);
            this.numericUpDown3.TabIndex = 3;
            this.numericUpDown3.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown3.ValueChanged += new System.EventHandler(this.PonthatarDisplay);
            // 
            // textBoxMin
            // 
            this.textBoxMin.Location = new System.Drawing.Point(47, 137);
            this.textBoxMin.Name = "textBoxMin";
            this.textBoxMin.ReadOnly = true;
            this.textBoxMin.Size = new System.Drawing.Size(100, 27);
            this.textBoxMin.TabIndex = 7;
            // 
            // textBoxMax
            // 
            this.textBoxMax.Location = new System.Drawing.Point(228, 137);
            this.textBoxMax.Name = "textBoxMax";
            this.textBoxMax.ReadOnly = true;
            this.textBoxMax.Size = new System.Drawing.Size(100, 27);
            this.textBoxMax.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(129, 103);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 22);
            this.label7.TabIndex = 9;
            this.label7.Text = "Pont Hatarok";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.WhileLoop);
            this.groupBox4.Controls.Add(this.textBoxSum);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.ForLoop);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.numericUpDownFakt);
            this.groupBox4.Location = new System.Drawing.Point(1112, 35);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(322, 290);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "5fel";
            // 
            // numericUpDownFakt
            // 
            this.numericUpDownFakt.Location = new System.Drawing.Point(73, 53);
            this.numericUpDownFakt.Name = "numericUpDownFakt";
            this.numericUpDownFakt.Size = new System.Drawing.Size(68, 27);
            this.numericUpDownFakt.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(22, 55);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(45, 22);
            this.label8.TabIndex = 1;
            this.label8.Text = "Fakt";
            // 
            // ForLoop
            // 
            this.ForLoop.Location = new System.Drawing.Point(43, 185);
            this.ForLoop.Name = "ForLoop";
            this.ForLoop.Size = new System.Drawing.Size(98, 53);
            this.ForLoop.TabIndex = 2;
            this.ForLoop.Text = "For";
            this.ForLoop.UseVisualStyleBackColor = true;
            this.ForLoop.Click += new System.EventHandler(this.ForLoop_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(190, 58);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 22);
            this.label9.TabIndex = 3;
            this.label9.Text = "Eredmeny";
            // 
            // textBoxSum
            // 
            this.textBoxSum.Location = new System.Drawing.Point(194, 96);
            this.textBoxSum.Name = "textBoxSum";
            this.textBoxSum.Size = new System.Drawing.Size(69, 27);
            this.textBoxSum.TabIndex = 4;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(745, 582);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(151, 46);
            this.button2.TabIndex = 5;
            this.button2.Text = "Exit";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // WhileLoop
            // 
            this.WhileLoop.Location = new System.Drawing.Point(165, 185);
            this.WhileLoop.Name = "WhileLoop";
            this.WhileLoop.Size = new System.Drawing.Size(98, 53);
            this.WhileLoop.TabIndex = 5;
            this.WhileLoop.Text = "While";
            this.WhileLoop.UseVisualStyleBackColor = true;
            this.WhileLoop.Click += new System.EventHandler(this.WhileLoop_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1492, 640);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.Fel1);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.Fel1.ResumeLayout(false);
            this.Fel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Jegy)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFakt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label HalmazLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox Fel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label KeruletLabel;
        private System.Windows.Forms.TextBox Terulet;
        private System.Windows.Forms.Label TeruletLabel;
        private System.Windows.Forms.TextBox Kerulet;
        private System.Windows.Forms.Button GombButton;
        private System.Windows.Forms.Button KorButton;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label JegyLabel;
        private System.Windows.Forms.NumericUpDown Jegy;
        private System.Windows.Forms.Label StringJegy;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxMax;
        private System.Windows.Forms.TextBox textBoxMin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDown3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDownFakt;
        private System.Windows.Forms.Button ForLoop;
        private System.Windows.Forms.TextBox textBoxSum;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button WhileLoop;
    }
}


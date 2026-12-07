namespace FormsList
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
            this.buttonExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.buttonShow = new System.Windows.Forms.Button();
            this.buttonFill = new System.Windows.Forms.Button();
            this.labelMax = new System.Windows.Forms.Label();
            this.labelMin = new System.Windows.Forms.Label();
            this.labelAvg = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.buttonCount = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.labelContains = new System.Windows.Forms.Label();
            this.buttonDesending = new System.Windows.Forms.Button();
            this.buttonAscending = new System.Windows.Forms.Button();
            this.buttonBogo = new System.Windows.Forms.Button();
            this.buttonSleep = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(154, 466);
            this.buttonExit.Margin = new System.Windows.Forms.Padding(5);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(125, 35);
            this.buttonExit.TabIndex = 0;
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "Adatok";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(29, 50);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(133, 244);
            this.listBox1.TabIndex = 2;
            // 
            // buttonShow
            // 
            this.buttonShow.Location = new System.Drawing.Point(65, 314);
            this.buttonShow.Name = "buttonShow";
            this.buttonShow.Size = new System.Drawing.Size(72, 30);
            this.buttonShow.TabIndex = 3;
            this.buttonShow.Text = "Show";
            this.buttonShow.UseVisualStyleBackColor = true;
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);
            // 
            // buttonFill
            // 
            this.buttonFill.Location = new System.Drawing.Point(181, 264);
            this.buttonFill.Name = "buttonFill";
            this.buttonFill.Size = new System.Drawing.Size(75, 33);
            this.buttonFill.TabIndex = 4;
            this.buttonFill.Text = "Fill";
            this.buttonFill.UseVisualStyleBackColor = true;
            this.buttonFill.Click += new System.EventHandler(this.buttonFill_Click);
            // 
            // labelMax
            // 
            this.labelMax.AutoSize = true;
            this.labelMax.Location = new System.Drawing.Point(177, 65);
            this.labelMax.Name = "labelMax";
            this.labelMax.Size = new System.Drawing.Size(43, 22);
            this.labelMax.TabIndex = 5;
            this.labelMax.Text = "Max";
            // 
            // labelMin
            // 
            this.labelMin.AutoSize = true;
            this.labelMin.Location = new System.Drawing.Point(177, 108);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(38, 22);
            this.labelMin.TabIndex = 6;
            this.labelMin.Text = "Min";
            // 
            // labelAvg
            // 
            this.labelAvg.AutoSize = true;
            this.labelAvg.Location = new System.Drawing.Point(177, 145);
            this.labelAvg.Name = "labelAvg";
            this.labelAvg.Size = new System.Drawing.Size(41, 22);
            this.labelAvg.TabIndex = 7;
            this.labelAvg.Text = "Avg";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(250, 66);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(100, 27);
            this.textBox1.TabIndex = 8;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(250, 105);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(100, 27);
            this.textBox2.TabIndex = 9;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(250, 145);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(100, 27);
            this.textBox3.TabIndex = 10;
            // 
            // buttonCount
            // 
            this.buttonCount.Location = new System.Drawing.Point(300, 264);
            this.buttonCount.Name = "buttonCount";
            this.buttonCount.Size = new System.Drawing.Size(75, 36);
            this.buttonCount.TabIndex = 11;
            this.buttonCount.Text = "Count";
            this.buttonCount.UseVisualStyleBackColor = true;
            this.buttonCount.Click += new System.EventHandler(this.buttonCount_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(181, 322);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 28);
            this.comboBox1.Sorted = true;
            this.comboBox1.TabIndex = 12;
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(332, 390);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(136, 27);
            this.textBoxInput.TabIndex = 13;
            this.textBoxInput.MouseEnter += new System.EventHandler(this.ConatinsNum);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(220, 390);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 22);
            this.label2.TabIndex = 14;
            this.label2.Text = "Benne van: ";
            // 
            // labelContains
            // 
            this.labelContains.AutoSize = true;
            this.labelContains.Location = new System.Drawing.Point(332, 424);
            this.labelContains.Name = "labelContains";
            this.labelContains.Size = new System.Drawing.Size(38, 22);
            this.labelContains.TabIndex = 15;
            this.labelContains.Text = "null";
            // 
            // buttonDesending
            // 
            this.buttonDesending.Location = new System.Drawing.Point(181, 206);
            this.buttonDesending.Name = "buttonDesending";
            this.buttonDesending.Size = new System.Drawing.Size(81, 37);
            this.buttonDesending.TabIndex = 16;
            this.buttonDesending.Text = "Desending";
            this.buttonDesending.UseVisualStyleBackColor = true;
            this.buttonDesending.Click += new System.EventHandler(this.SorsDesc);
            // 
            // buttonAscending
            // 
            this.buttonAscending.Location = new System.Drawing.Point(289, 206);
            this.buttonAscending.Name = "buttonAscending";
            this.buttonAscending.Size = new System.Drawing.Size(81, 37);
            this.buttonAscending.TabIndex = 17;
            this.buttonAscending.Text = "Ascending";
            this.buttonAscending.UseVisualStyleBackColor = true;
            this.buttonAscending.Click += new System.EventHandler(this.SortAsc);
            // 
            // buttonBogo
            // 
            this.buttonBogo.Location = new System.Drawing.Point(403, 204);
            this.buttonBogo.Name = "buttonBogo";
            this.buttonBogo.Size = new System.Drawing.Size(84, 39);
            this.buttonBogo.TabIndex = 18;
            this.buttonBogo.Text = "Bogo sort";
            this.buttonBogo.UseVisualStyleBackColor = true;
            this.buttonBogo.Click += new System.EventHandler(this.buttonBogo_Click);
            // 
            // buttonSleep
            // 
            this.buttonSleep.Location = new System.Drawing.Point(403, 263);
            this.buttonSleep.Name = "buttonSleep";
            this.buttonSleep.Size = new System.Drawing.Size(84, 39);
            this.buttonSleep.TabIndex = 19;
            this.buttonSleep.Text = "Sleep";
            this.buttonSleep.UseVisualStyleBackColor = true;
            this.buttonSleep.Click += new System.EventHandler(this.buttonSleep_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(526, 539);
            this.Controls.Add(this.buttonSleep);
            this.Controls.Add(this.buttonBogo);
            this.Controls.Add(this.buttonAscending);
            this.Controls.Add(this.buttonDesending);
            this.Controls.Add(this.labelContains);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.buttonCount);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.labelAvg);
            this.Controls.Add(this.labelMin);
            this.Controls.Add(this.labelMax);
            this.Controls.Add(this.buttonFill);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonExit);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.Button buttonFill;
        private System.Windows.Forms.Label labelMax;
        private System.Windows.Forms.Label labelMin;
        private System.Windows.Forms.Label labelAvg;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button buttonCount;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBoxInput;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelContains;
        private System.Windows.Forms.Button buttonDesending;
        private System.Windows.Forms.Button buttonAscending;
        private System.Windows.Forms.Button buttonBogo;
        private System.Windows.Forms.Button buttonSleep;
    }
}


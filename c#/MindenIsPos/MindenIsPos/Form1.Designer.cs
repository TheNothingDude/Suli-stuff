namespace MindenIsPos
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonSizeDown = new System.Windows.Forms.Button();
            this.buttonSizeUp = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.buttonOpDown = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonOpUp = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.HotPink;
            this.panel1.Controls.Add(this.buttonSizeDown);
            this.panel1.Controls.Add(this.buttonSizeUp);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(7, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(421, 84);
            this.panel1.TabIndex = 0;
            // 
            // buttonSizeDown
            // 
            this.buttonSizeDown.Location = new System.Drawing.Point(292, 18);
            this.buttonSizeDown.Name = "buttonSizeDown";
            this.buttonSizeDown.Size = new System.Drawing.Size(107, 39);
            this.buttonSizeDown.TabIndex = 3;
            this.buttonSizeDown.Text = "Csokkent";
            this.buttonSizeDown.UseVisualStyleBackColor = true;
            this.buttonSizeDown.Click += new System.EventHandler(this.buttonSizeUp_Click);
            // 
            // buttonSizeUp
            // 
            this.buttonSizeUp.Location = new System.Drawing.Point(170, 18);
            this.buttonSizeUp.Name = "buttonSizeUp";
            this.buttonSizeUp.Size = new System.Drawing.Size(91, 39);
            this.buttonSizeUp.TabIndex = 2;
            this.buttonSizeUp.Text = "Novel";
            this.buttonSizeUp.UseVisualStyleBackColor = true;
            this.buttonSizeUp.Click += new System.EventHandler(this.buttonSizeUp_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Meret";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Turquoise;
            this.panel2.Controls.Add(this.buttonOpDown);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.buttonOpUp);
            this.panel2.Location = new System.Drawing.Point(7, 375);
            this.panel2.Margin = new System.Windows.Forms.Padding(6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(421, 92);
            this.panel2.TabIndex = 1;
            // 
            // buttonOpDown
            // 
            this.buttonOpDown.Location = new System.Drawing.Point(292, 31);
            this.buttonOpDown.Name = "buttonOpDown";
            this.buttonOpDown.Size = new System.Drawing.Size(107, 39);
            this.buttonOpDown.TabIndex = 5;
            this.buttonOpDown.Text = "Csokkent";
            this.buttonOpDown.UseVisualStyleBackColor = true;
            this.buttonOpDown.Click += new System.EventHandler(this.buttonOpUp_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Atlatszosag";
            // 
            // buttonOpUp
            // 
            this.buttonOpUp.Location = new System.Drawing.Point(195, 31);
            this.buttonOpUp.Name = "buttonOpUp";
            this.buttonOpUp.Size = new System.Drawing.Size(91, 39);
            this.buttonOpUp.TabIndex = 4;
            this.buttonOpUp.Text = "Novel";
            this.buttonOpUp.UseVisualStyleBackColor = true;
            this.buttonOpUp.Click += new System.EventHandler(this.buttonOpUp_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(214, 26);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 37);
            this.button1.TabIndex = 2;
            this.button1.Text = "Fel Teljesen";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.MoveBox);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(235, 69);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(98, 37);
            this.button2.TabIndex = 3;
            this.button2.Text = "Fel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.MoveBox);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(235, 112);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(98, 37);
            this.button3.TabIndex = 4;
            this.button3.Text = "Kozep";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.MoveBox);
            // 
            // btnRight
            // 
            this.btnRight.Location = new System.Drawing.Point(339, 112);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(98, 37);
            this.btnRight.TabIndex = 5;
            this.btnRight.Text = "Jobbra";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.MoveBox);
            // 
            // btnLeft
            // 
            this.btnLeft.Location = new System.Drawing.Point(131, 112);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(98, 37);
            this.btnLeft.TabIndex = 6;
            this.btnLeft.Text = "Balra";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.MoveBox);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(235, 155);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(98, 37);
            this.button6.TabIndex = 7;
            this.button6.Text = "Le";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.MoveBox);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(212, 198);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(141, 37);
            this.button7.TabIndex = 8;
            this.button7.Text = "Le Teljesen";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.MoveBox);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(27, 97);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(98, 63);
            this.button8.TabIndex = 9;
            this.button8.Text = "Balra Teljesen";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.MoveBox);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(443, 101);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(98, 59);
            this.button9.TabIndex = 10;
            this.button9.Text = "Jobbra Teljesen";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.MoveBox);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.button1);
            this.panel3.Controls.Add(this.button9);
            this.panel3.Controls.Add(this.button2);
            this.panel3.Controls.Add(this.button8);
            this.panel3.Controls.Add(this.button3);
            this.panel3.Controls.Add(this.button7);
            this.panel3.Controls.Add(this.btnRight);
            this.panel3.Controls.Add(this.button6);
            this.panel3.Controls.Add(this.btnLeft);
            this.panel3.Location = new System.Drawing.Point(7, 108);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(545, 258);
            this.panel3.TabIndex = 11;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(711, 246);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(115, 54);
            this.button4.TabIndex = 12;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 581);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonSizeDown;
        private System.Windows.Forms.Button buttonSizeUp;
        private System.Windows.Forms.Button buttonOpDown;
        private System.Windows.Forms.Button buttonOpUp;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button4;
    }
}


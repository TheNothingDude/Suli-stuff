namespace DonatBoltja
{
    partial class Termek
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.termekNev = new System.Windows.Forms.Label();
            this.termekAr = new System.Windows.Forms.Label();
            this.TermekDarab = new System.Windows.Forms.Label();
            this.buttonPlus = new System.Windows.Forms.Button();
            this.buttonMinus = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // termekNev
            // 
            this.termekNev.AutoSize = true;
            this.termekNev.Location = new System.Drawing.Point(16, 17);
            this.termekNev.Name = "termekNev";
            this.termekNev.Size = new System.Drawing.Size(51, 20);
            this.termekNev.TabIndex = 0;
            this.termekNev.Text = "label1";
            // 
            // termekAr
            // 
            this.termekAr.AutoSize = true;
            this.termekAr.Location = new System.Drawing.Point(201, 16);
            this.termekAr.Name = "termekAr";
            this.termekAr.Size = new System.Drawing.Size(51, 20);
            this.termekAr.TabIndex = 1;
            this.termekAr.Text = "label1";
            // 
            // TermekDarab
            // 
            this.TermekDarab.AutoSize = true;
            this.TermekDarab.Location = new System.Drawing.Point(484, 15);
            this.TermekDarab.Name = "TermekDarab";
            this.TermekDarab.Size = new System.Drawing.Size(22, 20);
            this.TermekDarab.TabIndex = 2;
            this.TermekDarab.Text = "0 ";
            // 
            // buttonPlus
            // 
            this.buttonPlus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.buttonPlus.Location = new System.Drawing.Point(336, 13);
            this.buttonPlus.Name = "buttonPlus";
            this.buttonPlus.Size = new System.Drawing.Size(28, 24);
            this.buttonPlus.TabIndex = 3;
            this.buttonPlus.Text = "+";
            this.buttonPlus.UseVisualStyleBackColor = true;
            this.buttonPlus.Click += new System.EventHandler(this.buttonPlus_Click);
            // 
            // buttonMinus
            // 
            this.buttonMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.buttonMinus.Location = new System.Drawing.Point(370, 12);
            this.buttonMinus.Name = "buttonMinus";
            this.buttonMinus.Size = new System.Drawing.Size(24, 24);
            this.buttonMinus.TabIndex = 4;
            this.buttonMinus.Text = "-";
            this.buttonMinus.UseVisualStyleBackColor = true;
            this.buttonMinus.Click += new System.EventHandler(this.buttonMinus_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(512, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "db";
            // 
            // Termek
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonMinus);
            this.Controls.Add(this.buttonPlus);
            this.Controls.Add(this.TermekDarab);
            this.Controls.Add(this.termekAr);
            this.Controls.Add(this.termekNev);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Termek";
            this.Size = new System.Drawing.Size(666, 53);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label termekNev;
        private System.Windows.Forms.Label termekAr;
        private System.Windows.Forms.Label TermekDarab;
        private System.Windows.Forms.Button buttonPlus;
        private System.Windows.Forms.Button buttonMinus;
        private System.Windows.Forms.Label label1;
    }
}

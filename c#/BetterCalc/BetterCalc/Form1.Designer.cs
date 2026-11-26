namespace BetterCalc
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            textBox1 = new TextBox();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(44, 250);
            button1.Margin = new Padding(5, 6, 5, 6);
            button1.Name = "button1";
            button1.Size = new Size(65, 65);
            button1.TabIndex = 0;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Input;
            // 
            // button2
            // 
            button2.Location = new Point(119, 250);
            button2.Margin = new Padding(5, 6, 5, 6);
            button2.Name = "button2";
            button2.Size = new Size(65, 65);
            button2.TabIndex = 1;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Input;
            // 
            // button3
            // 
            button3.Location = new Point(194, 250);
            button3.Margin = new Padding(5, 6, 5, 6);
            button3.Name = "button3";
            button3.Size = new Size(65, 65);
            button3.TabIndex = 2;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Input;
            // 
            // button4
            // 
            button4.Location = new Point(194, 173);
            button4.Margin = new Padding(5, 6, 5, 6);
            button4.Name = "button4";
            button4.Size = new Size(65, 65);
            button4.TabIndex = 5;
            button4.Text = "6";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Input;
            // 
            // button5
            // 
            button5.Location = new Point(119, 173);
            button5.Margin = new Padding(5, 6, 5, 6);
            button5.Name = "button5";
            button5.Size = new Size(65, 65);
            button5.TabIndex = 4;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Input;
            // 
            // button6
            // 
            button6.Location = new Point(44, 173);
            button6.Margin = new Padding(5, 6, 5, 6);
            button6.Name = "button6";
            button6.Size = new Size(65, 65);
            button6.TabIndex = 3;
            button6.Text = "4";
            button6.UseVisualStyleBackColor = true;
            button6.Click += Input;
            // 
            // button7
            // 
            button7.Location = new Point(194, 96);
            button7.Margin = new Padding(5, 6, 5, 6);
            button7.Name = "button7";
            button7.Size = new Size(65, 65);
            button7.TabIndex = 8;
            button7.Text = "9";
            button7.UseVisualStyleBackColor = true;
            button7.Click += Input;
            // 
            // button8
            // 
            button8.Location = new Point(119, 96);
            button8.Margin = new Padding(5, 6, 5, 6);
            button8.Name = "button8";
            button8.Size = new Size(65, 65);
            button8.TabIndex = 7;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += Input;
            // 
            // button9
            // 
            button9.Location = new Point(44, 96);
            button9.Margin = new Padding(5, 6, 5, 6);
            button9.Name = "button9";
            button9.Size = new Size(65, 65);
            button9.TabIndex = 6;
            button9.Text = "7";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Input;
            // 
            // button10
            // 
            button10.Location = new Point(435, 96);
            button10.Margin = new Padding(5, 6, 5, 6);
            button10.Name = "button10";
            button10.Size = new Size(65, 142);
            button10.TabIndex = 9;
            button10.Text = "+";
            button10.UseVisualStyleBackColor = true;
            button10.Click += Input;
            // 
            // button11
            // 
            button11.Location = new Point(433, 250);
            button11.Margin = new Padding(5, 6, 5, 6);
            button11.Name = "button11";
            button11.Size = new Size(65, 142);
            button11.TabIndex = 10;
            button11.Text = "=";
            button11.UseVisualStyleBackColor = true;
            button11.Click += Calc;
            // 
            // button12
            // 
            button12.Location = new Point(44, 323);
            button12.Margin = new Padding(5, 6, 5, 6);
            button12.Name = "button12";
            button12.Size = new Size(140, 65);
            button12.TabIndex = 11;
            button12.Text = "0";
            button12.UseVisualStyleBackColor = true;
            button12.Click += Input;
            // 
            // button13
            // 
            button13.Location = new Point(194, 323);
            button13.Margin = new Padding(5, 6, 5, 6);
            button13.Name = "button13";
            button13.Size = new Size(65, 65);
            button13.TabIndex = 12;
            button13.Text = "-";
            button13.UseVisualStyleBackColor = true;
            button13.Click += Input;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 29);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(488, 36);
            textBox1.TabIndex = 13;
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // button14
            // 
            button14.Location = new Point(263, 96);
            button14.Margin = new Padding(5, 6, 5, 6);
            button14.Name = "button14";
            button14.Size = new Size(65, 65);
            button14.TabIndex = 14;
            button14.Text = "C";
            button14.UseVisualStyleBackColor = true;
            button14.Click += Clear;
            // 
            // button15
            // 
            button15.Location = new Point(263, 173);
            button15.Margin = new Padding(5, 6, 5, 6);
            button15.Name = "button15";
            button15.Size = new Size(65, 65);
            button15.TabIndex = 15;
            button15.Text = "/";
            button15.UseVisualStyleBackColor = true;
            button15.Click += Input;
            // 
            // button16
            // 
            button16.Location = new Point(263, 250);
            button16.Margin = new Padding(5, 6, 5, 6);
            button16.Name = "button16";
            button16.Size = new Size(65, 65);
            button16.TabIndex = 16;
            button16.Text = "*";
            button16.UseVisualStyleBackColor = true;
            button16.Click += Input;
            // 
            // button17
            // 
            button17.Location = new Point(263, 323);
            button17.Margin = new Padding(5, 6, 5, 6);
            button17.Name = "button17";
            button17.Size = new Size(65, 65);
            button17.TabIndex = 17;
            button17.Text = "^";
            button17.UseVisualStyleBackColor = true;
            button17.Click += Input;
            // 
            // button18
            // 
            button18.Location = new Point(338, 323);
            button18.Margin = new Padding(5, 6, 5, 6);
            button18.Name = "button18";
            button18.Size = new Size(65, 65);
            button18.TabIndex = 20;
            button18.Text = "tan";
            button18.UseVisualStyleBackColor = true;
            button18.Click += Input;
            // 
            // button19
            // 
            button19.Location = new Point(338, 250);
            button19.Margin = new Padding(5, 6, 5, 6);
            button19.Name = "button19";
            button19.Size = new Size(65, 65);
            button19.TabIndex = 19;
            button19.Text = "cos";
            button19.UseVisualStyleBackColor = true;
            button19.Click += Input;
            // 
            // button20
            // 
            button20.Location = new Point(338, 173);
            button20.Margin = new Padding(5, 6, 5, 6);
            button20.Name = "button20";
            button20.Size = new Size(65, 65);
            button20.TabIndex = 18;
            button20.Text = "sin";
            button20.UseVisualStyleBackColor = true;
            button20.Click += Input;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(512, 430);
            Controls.Add(button18);
            Controls.Add(button19);
            Controls.Add(button20);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(textBox1);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private TextBox textBox1;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
        private Button button20;
    }
}

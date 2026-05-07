namespace calcolatrice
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
            label1 = new Label();
            button1 = new Button();
            num1Txt = new TextBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            num2Txt = new TextBox();
            label2 = new Label();
            lblRis = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(138, 76);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "Numero 1";
            // 
            // button1
            // 
            button1.Location = new Point(409, 161);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // num1Txt
            // 
            num1Txt.Location = new Point(120, 120);
            num1Txt.Name = "num1Txt";
            num1Txt.Size = new Size(127, 27);
            num1Txt.TabIndex = 3;
            // 
            // button2
            // 
            button2.Location = new Point(407, 223);
            button2.Name = "button2";
            button2.Size = new Size(96, 29);
            button2.TabIndex = 9;
            button2.Text = "x";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(557, 161);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 10;
            button3.Text = "-";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(557, 223);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 11;
            button4.Text = "/";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // num2Txt
            // 
            num2Txt.Location = new Point(120, 261);
            num2Txt.Name = "num2Txt";
            num2Txt.Size = new Size(125, 27);
            num2Txt.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(135, 227);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 6;
            label2.Text = "Numero 2";
            // 
            // lblRis
            // 
            lblRis.AutoSize = true;
            lblRis.Location = new Point(504, 326);
            lblRis.Name = "lblRis";
            lblRis.Size = new Size(67, 20);
            lblRis.TabIndex = 12;
            lblRis.Text = "Risultato";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblRis);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(num1Txt);
            Controls.Add(button1);
            Controls.Add(num2Txt);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private TextBox num1Txt;
        private Button button2;
        private Button button3;
        private Button button4;
        private TextBox num2Txt;
        private Label label2;
        private Label lblRis;
    }
}

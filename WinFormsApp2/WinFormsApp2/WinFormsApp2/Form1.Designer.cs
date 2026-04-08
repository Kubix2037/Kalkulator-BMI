namespace WinFormsApp2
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
            Wzrosttext = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            progressBar1 = new ProgressBar();
            progbmi = new Label();
            SuspendLayout();
            // 
            // Wzrosttext
            // 
            Wzrosttext.Location = new Point(32, 79);
            Wzrosttext.Name = "Wzrosttext";
            Wzrosttext.Size = new Size(100, 23);
            Wzrosttext.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(197, 79);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 34);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 2;
            label1.Text = "Wzrost [m]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(210, 34);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 3;
            label2.Text = "Waga [kg]";
            // 
            // button1
            // 
            button1.Location = new Point(68, 122);
            button1.Name = "button1";
            button1.Size = new Size(203, 23);
            button1.TabIndex = 4;
            button1.Text = "Oblicz BMI";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(137, 158);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 5;
            label3.Text = "Twoje BMI";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(68, 176);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(181, 29);
            progressBar1.TabIndex = 6;
            // 
            // progbmi
            // 
            progbmi.AutoSize = true;
            progbmi.Location = new Point(147, 214);
            progbmi.Name = "progbmi";
            progbmi.Size = new Size(0, 15);
            progbmi.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 450);
            Controls.Add(progbmi);
            Controls.Add(progressBar1);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(Wzrosttext);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Wzrosttext;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private Button button1;
        private Label label3;
        private ProgressBar progressBar1;
        private Label progbmi;
    }
}

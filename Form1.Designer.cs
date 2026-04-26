namespace ReCortex_1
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
            panel1 = new Panel();
            btnStart = new Button();
            textForName = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(187, 187, 187);
            panel1.Controls.Add(btnStart);
            panel1.Controls.Add(textForName);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(170, 72);
            panel1.Name = "panel1";
            panel1.Size = new Size(451, 312);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(9, 32, 47);
            btnStart.FlatAppearance.BorderColor = Color.White;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(168, 221);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start ";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // textForName
            // 
            textForName.Font = new Font("Sylfaen", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textForName.ForeColor = Color.FromArgb(49, 66, 94);
            textForName.Location = new Point(34, 114);
            textForName.Multiline = true;
            textForName.Name = "textForName";
            textForName.Size = new Size(382, 49);
            textForName.TabIndex = 1;
            textForName.Text = "Enter Your Name : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Javanese Text", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(20, 37, 61);
            label1.Location = new Point(2, 23);
            label1.Name = "label1";
            label1.Size = new Size(451, 84);
            label1.TabIndex = 0;
            label1.Text = "Hello , Persevering one !";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 62, 80);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textForName;
        private Button btnStart;
    }
}

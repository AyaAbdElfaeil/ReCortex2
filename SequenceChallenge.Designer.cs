namespace ReCortex_1
{
    partial class SequenceChallenge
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
            lblChallenge = new Label();
            lblInstructions = new Label();
            lblScore = new Label();
            btnCheck = new Button();
            txtNextNumber = new TextBox();
            SuspendLayout();
            // 
            // lblChallenge
            // 
            lblChallenge.AutoSize = true;
            lblChallenge.Font = new Font("Microsoft Sans Serif", 24F);
            lblChallenge.Location = new Point(268, 71);
            lblChallenge.Name = "lblChallenge";
            lblChallenge.Size = new Size(152, 55);
            lblChallenge.TabIndex = 0;
            lblChallenge.Text = "label1";
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.Font = new Font("Segoe UI", 12F);
            lblInstructions.Location = new Point(58, 183);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(297, 32);
            lblInstructions.TabIndex = 1;
            lblInstructions.Text = "What is the next number ?";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(145, 293);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(75, 25);
            lblScore.TabIndex = 2;
            lblScore.Text = "Score: 0";
            lblScore.Click += lblScore_Click;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(505, 284);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(112, 34);
            btnCheck.TabIndex = 3;
            btnCheck.Text = "Submit";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click_1;
            // 
            // txtNextNumber
            // 
            txtNextNumber.Font = new Font("Segoe UI", 12F);
            txtNextNumber.Location = new Point(491, 183);
            txtNextNumber.Name = "txtNextNumber";
            txtNextNumber.Size = new Size(150, 39);
            txtNextNumber.TabIndex = 4;
            txtNextNumber.TextAlign = HorizontalAlignment.Center;
            // 
            // SequenceChallenge
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtNextNumber);
            Controls.Add(btnCheck);
            Controls.Add(lblScore);
            Controls.Add(lblInstructions);
            Controls.Add(lblChallenge);
            Name = "SequenceChallenge";
            Text = "SequenceChallenge";
            Load += SequenceChallenge_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblChallenge;
        private Label lblInstructions;
        private Label lblScore;
        private Button btnCheck;
        private TextBox txtNextNumber;
    }
}
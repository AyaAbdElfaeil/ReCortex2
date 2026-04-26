namespace ReCortex_1
{
    partial class ChallengeForm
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
            components = new System.ComponentModel.Container();
            lblDescription = new Label();
            lblNumbers = new Label();
            txtAnswer = new TextBox();
            gametimer = new System.Windows.Forms.Timer(components);
            btnCheck = new Button();
            SuspendLayout();
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Microsoft Sans Serif", 14F);
            lblDescription.Location = new Point(239, 27);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(316, 32);
            lblDescription.TabIndex = 0;
            lblDescription.Text = "Memorize the  numbers ";
            // 
            // lblNumbers
            // 
            lblNumbers.AutoSize = true;
            lblNumbers.Font = new Font("Segoe UI", 36F);
            lblNumbers.Location = new Point(128, 96);
            lblNumbers.Name = "lblNumbers";
            lblNumbers.Size = new Size(579, 96);
            lblNumbers.TabIndex = 1;
            lblNumbers.Text = "50 - 60 - 70 - 80 ";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(112, 229);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(150, 31);
            txtAnswer.TabIndex = 2;
            txtAnswer.Visible = false;
            // 
            // gametimer
            // 
            gametimer.Enabled = true;
            gametimer.Interval = 30000;
            gametimer.Tick += gametimer_Tick;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(332, 226);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(112, 34);
            btnCheck.TabIndex = 3;
            btnCheck.Text = "Submit";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Visible = false;
            btnCheck.Click += btnCheck_Click;
            // 
            // ChallengeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCheck);
            Controls.Add(txtAnswer);
            Controls.Add(lblNumbers);
            Controls.Add(lblDescription);
            Name = "ChallengeForm";
            Text = "ChallengeForm";
            Load += ChallengeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDescription;
        private Label lblNumbers;
        private TextBox txtAnswer;
        private System.Windows.Forms.Timer gametimer;
        private Button btnCheck;
    }
}
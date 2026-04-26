namespace ReCortex_1
{
    partial class TextFocusChallenge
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
            lblChallengeText = new Label();
            txtAnswer = new TextBox();
            btnCheck = new Button();
            gametimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblChallengeText
            // 
            lblChallengeText.AutoSize = true;
            lblChallengeText.Font = new Font("Segoe UI", 16F);
            lblChallengeText.Location = new Point(347, 30);
            lblChallengeText.Name = "lblChallengeText";
            lblChallengeText.Size = new Size(105, 45);
            lblChallengeText.TabIndex = 0;
            lblChallengeText.Text = "label1";
            lblChallengeText.Click += lblChallengeText_Click;
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(347, 129);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(150, 31);
            txtAnswer.TabIndex = 1;
            txtAnswer.Text = "CheckAnswer";
            txtAnswer.Visible = false;
            txtAnswer.TextChanged += txtAnswer_TextChanged;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(608, 127);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(112, 34);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Submit";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Visible = false;
            btnCheck.Click += btnCheck_Click;
            // 
            // gametimer
            // 
            gametimer.Enabled = true;
            gametimer.Interval = 5000;
            gametimer.Tick += gametimer_Tick_1;
            // 
            // btn1
            // 
            
            // 
            // button1
            // 
            
            // 
            // button3
            //
            // 
            // TextFocusChallenge
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCheck);
            Controls.Add(txtAnswer);
            Controls.Add(lblChallengeText);
            Name = "TextFocusChallenge";
            Text = "TextFocusChallenge";
            Load += TextFocusChallenge_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblChallengeText;
        private TextBox txtAnswer;
        private Button btnCheck;
        private System.Windows.Forms.Timer gametimer;

    }
}
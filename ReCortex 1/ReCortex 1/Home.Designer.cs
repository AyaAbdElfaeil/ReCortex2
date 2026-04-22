namespace ReCortex_1
{
    partial class Home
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
            Sequence = new Button();
            Quiz = new Button();
            Memory = new Button();
            SuspendLayout();
            // 
            // Sequence
            // 
            Sequence.Location = new Point(48, 63);
            Sequence.Name = "Sequence";
            Sequence.Size = new Size(112, 34);
            Sequence.TabIndex = 0;
            Sequence.Text = "Sequence";
            Sequence.UseVisualStyleBackColor = true;
            Sequence.Click += Sequence_Click;
            // 
            // Quiz
            // 
            Quiz.Location = new Point(48, 174);
            Quiz.Name = "Quiz";
            Quiz.Size = new Size(112, 34);
            Quiz.TabIndex = 1;
            Quiz.Text = "Quiz";
            Quiz.UseVisualStyleBackColor = true;
            Quiz.Click += Quiz_Click;
            // 
            // Memory
            // 
            Memory.Location = new Point(48, 114);
            Memory.Name = "Memory";
            Memory.Size = new Size(112, 34);
            Memory.TabIndex = 2;
            Memory.Text = "Memory";
            Memory.UseVisualStyleBackColor = true;
            Memory.Click += Memory_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Memory);
            Controls.Add(Quiz);
            Controls.Add(Sequence);
            ForeColor = SystemColors.Highlight;
            Name = "Home";
            Text = "Home";
            ResumeLayout(false);
        }

        #endregion

        private Button Sequence;
        private Button Quiz;
        private Button Memory;
    }
}
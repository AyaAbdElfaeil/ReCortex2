using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReCortex_1
{
    public partial class Home : Form
    {
        public static int totalpoints = 0;
        System.Windows.Forms.Timer usageTimer = new System.Windows.Forms.Timer();
        public Home()
        {
            InitializeComponent();
            usageTimer.Interval = 3000;
            usageTimer.Tick += usageTimer_Tick;
            usageTimer.Start();
        }

        private void Sequence_Click(object sender, EventArgs e)
        {
            SequenceChallenge s = new SequenceChallenge();
            s.Show();
            this.Hide();
        }

        private void Quiz_Click(object sender, EventArgs e)
        {
            TextFocusChallenge q = new TextFocusChallenge();
            q.Show();
            this.Hide();
        }

        private void Memory_Click(object sender, EventArgs e)
        {
            ChallengeForm m = new ChallengeForm();
            m.Show();
            this.Hide();
        }
        private void usageTimer_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value += 1;
                totalpoints += 5;
                lblPoints.Text = "Points: " + totalpoints.ToString();
            }
            else
            {
                usageTimer.Stop();
                MessageBox.Show("Well done, hero! You collected " + totalpoints + "points");

            }
            if (progressBar1.Value == 80)
            {
                MessageBox.Show("Warning: You have been active for too long. Take a break to avoid BrainRot!");

            }
            if
               (progressBar1.Value == 50)
            {
                MessageBox.Show("You have already spent half of the time!");
            }

        }

        private void UpdateRewards()
        {
            progressBar1.Value = totalpoints;
            if(totalpoints >= 100)
            {
            progressBar1.ForeColor = Color.Gold;
           
            this.BackColor = Color.LightGoldenrodYellow;
            }
         }

    }


}

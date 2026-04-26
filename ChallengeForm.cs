using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReCortex_1
{
    public partial class ChallengeForm : Form
    {
        NumberMemoryChallenge game = new
            NumberMemoryChallenge();
        public ChallengeForm()
        {
            InitializeComponent();
        }
        private void ChallengeForm_Load(object sender, EventArgs e)
        {
            Random rd = new Random();
            int num1 = rd.Next(10, 100);
            int num2 = rd.Next(10, 100);
            int num3 = rd.Next(10, 100);
            int num4 = rd.Next(10, 100);

            lblNumbers.Text = num1 + " - " + num2 + " - " + num3 + " - " + num4;

            txtAnswer.Visible = false;
            btnCheck.Visible = false;
            gametimer.Start();
        }

        private void gametimer_Tick(object sender, EventArgs e)
        {

            gametimer.Stop();
            lblNumbers.Visible = false;
            lblDescription.Text = "Time is Up! Enter the numbers you saw ";
            txtAnswer.Visible = true;
            btnCheck.Visible = true;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string userInputClean = txtAnswer.Text.Replace(" ", "").Replace("-", "");
            string correctClean = lblNumbers.Text.Replace(" ", "").Replace("-", "");

            if (userInputClean == correctClean)
            {
                MessageBox.Show("Great job ! correct Answer.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Wrong!\nYour input: " + txtAnswer.Text + "\nActual answer: " + lblNumbers.Text);
            }
        }
    }
    }

        
    
  


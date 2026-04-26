using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace ReCortex_1
{
    public partial class TextFocusChallenge : Form
    {
        int questionNumber = 0;
        int randomIndex;

        string[] paragraphs = {
            "Ahmed went to the store and bought 3 apples and one orange in the evening.",
            "The ReCortex system relies on AI and was developed in 2026 in Egypt.",
            "Tropical forests are known for tall trees, heavy rain, and rare animals."
        };

        string[,] questions = {
            { "Who went to the store?", "How many apples?", "When did he go?" },
            { "What is the system name?", "In which year was it developed?", "Where was it developed?" },
            { "What defines the trees?", "How is the rain?", "What kind of animals?" }
        };

        string[,] answers = {
            { "Ahmed", "3", "Evening" },
            { "ReCortex", "2026", "Egypt" },
            { "Tall", "Heavy", "Rare" }
        };

        public TextFocusChallenge()
        {
            InitializeComponent();
        }

        private void TextFocusChallenge_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            randomIndex = rnd.Next(0, paragraphs.Length);

            lblChallengeText.Text = paragraphs[randomIndex];
            txtAnswer.Visible = false;
            btnCheck.Visible = false;
            
            gametimer.Interval = 2000;
            gametimer.Start();
        }

        private void gametimer_Tick(object sender, EventArgs e)
        {
            gametimer.Stop();
            questionNumber = 1;
            lblChallengeText.Text = questions[randomIndex, 0];

            txtAnswer.Visible = true;
            btnCheck.Visible = true;
            txtAnswer.Clear();
        }



        private void btnCheck_Click(object sender, EventArgs e)
        {
            string userAns = txtAnswer.Text.Trim();

            if (userAns.Equals(answers[randomIndex, questionNumber - 1], StringComparison.OrdinalIgnoreCase))
            {
                if (questionNumber < 3)
                {
                    lblChallengeText.Text = questions[randomIndex, questionNumber];
                    questionNumber++;
                    txtAnswer.Clear();
                }
                else
                {
                    MessageBox.Show("Excellent! You completed the challenge.");
                    this.BackColor = System.Drawing.Color.LightBlue;
                }
            }
            else
            {
                MessageBox.Show("Wrong answer, please try again.");
            }
        }

        private void TextFocusChallenge_Load_1(object sender, EventArgs e)
        {
            Random rnd = new Random();
            randomIndex = rnd.Next(0, paragraphs.Length);

            lblChallengeText.Text = paragraphs[randomIndex];
            txtAnswer.Visible = false;
            btnCheck.Visible = false;

            gametimer.Interval = 8000;
            gametimer.Start();
        }

        private void gametimer_Tick_1(object sender, EventArgs e)
        {
            gametimer.Stop();
            questionNumber = 1;
            lblChallengeText.Text = questions[randomIndex, 0];

            txtAnswer.Visible = true;
            btnCheck.Visible = true;
            txtAnswer.Clear();
        }
       

        private void txtAnswer_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblChallengeText_Click(object sender, EventArgs e)
        {

        }
    }
}
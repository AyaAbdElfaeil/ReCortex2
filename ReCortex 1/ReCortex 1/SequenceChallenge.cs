using System;
using System.Windows.Forms;

namespace ReCortex_1
{
    public partial class SequenceChallenge : Form
    {
        int correctAnswer;
        int score = 0;
        Random rnd = new Random();

        public SequenceChallenge()
        {
            InitializeComponent();
        }

        private void SequenceChallenge_Load(object sender, EventArgs e)
        {
            GenerateSequence();
        }

        void GenerateSequence()
        {
            int start = rnd.Next(1, 20);
            int step = rnd.Next(2, 8);
            int patternType = rnd.Next(1, 4);

            string sequenceDisplay = "";
            int current = start;

            for (int i = 0; i < 4; i++)
            {
                sequenceDisplay += current + " , ";
                if (patternType == 1) current += step;
                else if (patternType == 2) current -= step;
                else current *= 2;
            }

            lblChallenge.Text = sequenceDisplay + " ??";
            correctAnswer = current;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtNextNumber.Text, out int userGuess))
            {
                if (userGuess == correctAnswer)
                {
                    score++;
                    lblScore.Text = "Score: " + score;
                    MessageBox.Show("Correct!");
                    txtNextNumber.Clear();
                    GenerateSequence();
                }
                else
                {
                    MessageBox.Show("Wrong! Answer was: " + correctAnswer);
                    this.Close();
                }
            }
        }

        private void btnCheck_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtNextNumber.Text, out int userGuess))
            {
                if (userGuess == correctAnswer)
                {
                    score++;
                    lblScore.Text = "Score: " + score;
                    MessageBox.Show("Correct!");
                    txtNextNumber.Clear();
                    GenerateSequence();
                }
                else
                {
                    MessageBox.Show("Wrong! Answer was: " + correctAnswer);
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Please enter a number!");
            }
        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }
    }
}

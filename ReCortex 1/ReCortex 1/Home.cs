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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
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
    }
}

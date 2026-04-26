using System;
using System.Windows.Forms;

namespace ReCortex_1
{
    
    public class Challenge : Form
    {
        public string Description { get; set; }
        public int RewardPoints { get; set; }

        public virtual bool CheckAnswer(string userResponse)
        {
            return false;
        }
    }
}
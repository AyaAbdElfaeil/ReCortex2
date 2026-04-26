using System;


namespace ReCortex_1

    
    {

    public class VisualChallenge : Challenge
    {
        public int TargetX { get; set; }
        public int TargetY { get; set; }

        public VisualChallenge()
        {
            Description = "Find the difference between the two images:";
            TargetX = 100;
            TargetY = 150;
            RewardPoints = 25;
        }

        public override bool CheckAnswer(string userResponse)
        {
            return userResponse == "Found";
        }
    }
}


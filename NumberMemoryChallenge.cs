using System;

namespace ReCortex_1
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class NumberMemoryChallenge
    {
        private Random _rnd = new Random();
        public string CorrectAnswer { get; private set; }
        public int Points { get; private set; }

        public string GenerateNewLevel(int count)
        {
            List<int> numbers = new List<int>();

            for (int i = 0; i < count; i++)
            {
                numbers.Add(_rnd.Next(10, 100));
            }

            CorrectAnswer = string.Join(",", numbers);
            return string.Join(" - ", numbers);
        }

        public bool ValidateAnswer(string userInput)
        {
            string cleanInput = userInput.Trim().Replace(" ", "");

            if (cleanInput == CorrectAnswer)
            {
                Points += 20;
                return true;
            }

            return false;
        }
    }
}
   
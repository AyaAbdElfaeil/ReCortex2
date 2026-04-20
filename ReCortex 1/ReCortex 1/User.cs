using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReCortex_1
{
    public  class User
    {
        public string _name {  get; set; }
        public int _totalPoint {  get; set; }
        public TimeSpan _dTimeLimit {  get; set; }
        public TimeSpan _currentTime { get; set; }
        public DateTime _lastLogIn {  get; set; }
        
        public BrainRotLevel _currentLevel { get; set; }
        public User(string name ,TimeSpan initialLimit, BrainRotLevel _startinglevel)
        {
            _name = name;
            _totalPoint = 0;
             _currentLevel = _startinglevel;
            _dTimeLimit = TimeSpan.FromHours(initialLimit.Hours);
            _currentTime = TimeSpan.Zero;
            _lastLogIn = DateTime.Now;

        }


    }
}

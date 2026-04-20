using System;
using System.IO;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;

namespace ReCortex_1
{
    public class DataManager
    {
        private string filePath = "UserData.txt";
        public void SaveData(User user)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.WriteLine(user._name);
                    sw.WriteLine(user._totalPoint);
                    sw.WriteLine(user._dTimeLimit.ToString());
                    sw.WriteLine(user._currentTime.ToString());
                    sw.WriteLine(user._lastLogIn.ToString());
                    sw.WriteLine(user._currentLevel.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حصلت مشكلة و انا بحفظ:" + ex.Message);
            }

        }
                    public User LoadData()
                        {
            try
            {
                if (File.Exists(filePath)) {
                    string[] lines = File.ReadAllLines(filePath);
                    string name = lines[0];
                    int points = int.Parse(lines[1]);
                    TimeSpan limit = TimeSpan.Parse(lines[2]);
                    TimeSpan currentT = TimeSpan.Parse(lines[3]);
                    DateTime lastlog = DateTime.Parse(lines[4]);
                    BrainRotLevel level = (BrainRotLevel)Enum.Parse(typeof(BrainRotLevel), lines[5]);
                    User loadedUser = new User(name, limit, level);
                    loadedUser._totalPoint = points;
                    loadedUser._currentTime = currentT;
                    loadedUser._lastLogIn = lastlog;
                    return loadedUser;

                }
            }
            catch (Exception ex)
            { 


                        
                        MessageBox.Show("مشكلة فى تحميل البيانات:" + ex.Message);
                        }
                    return null;
                }

        }
}

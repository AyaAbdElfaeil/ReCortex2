using System.Drawing.Drawing2D;

namespace ReCortex_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(btnStart.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(btnStart.Width - 20, btnStart.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, btnStart.Height - 20, 20, 20, 90, 90);
            path.CloseAllFigures();
            btnStart.Region = new Region(path);
            GraphicsPath formPath = new GraphicsPath();
            formPath.AddArc(0, 0, 20, 20, 180, 90);
            formPath.AddArc(this.Width - 20, 0, 20, 20, 270, 90);
            formPath.AddArc(this.Width - 20, this.Height - 20, 20, 20, 0, 90);
            formPath.AddArc(0, this.Height - 20, 20, 20, 90, 90);
            formPath.CloseAllFigures();
            this.Region = new Region(formPath);

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnStart_MouseEnter(object sender, EventArgs e)
        {
            btnStart.BackColor = Color.DarkBlue;
        }

        private void btnStart_MouseLeave(object sender, EventArgs e)
        {
            btnStart.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textForName.Text))
            {
                MessageBox.Show("Please , Frist Enter Your Name ");
                return;
            }
            string userName= textForName.Text;
            DataManager manager = new DataManager();
            User currentUser = manager.LoadData();
            if (currentUser==null||currentUser._name !=userName)
            {
                currentUser = new User(userName, TimeSpan.FromHours(2), BrainRotLevel.Healthy);
                manager.SaveData(currentUser);
            }

            Quiz test = new Quiz();
            test._userName = textForName.Text;
            test.Show();
            this.Hide();
        }
    }
}

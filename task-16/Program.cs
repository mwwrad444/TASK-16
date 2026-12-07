namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random r = new Random();
        int xal, vaxt;
        private void Form1_Load(object sender, EventArgs e)
        {
            ulduz.Visible = false;
        }
        void Yeni()
        {
            xal = 0;
            vaxt = 30;
            lblXal.Text = "Xal: " + xal;
            lblVaxt.Text = "Vaxt: " + vaxt;
            btnBasla.Enabled = false;
            ulduz.Visible = true;
            Yerlesdir(ulduz);
            timer1.Start();
            timer2.Start();
        }
        void Yerlesdir(Button p)
        {
            p.Left = r.Next(0, ClientSize.Width - p.Width);
            p.Top = r.Next(70, ClientSize.Height - p.Height);
        }
        private void btnBasla_Click(object sender, EventArgs e)
        {
            Yeni();
        }
        private void ulduz_Click(object sender, EventArgs e)
        {
            xal++;
            lblXal.Text = "Xal: " + xal;
            Yerlesdir(ulduz);
            timer2.Stop();
            timer2.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            lblVaxt.Text = "Vaxt: " + vaxt;
            if (vaxt == 0)
            {
                timer1.Stop();
                timer2.Stop();
                ulduz.Visible = false;
                btnBasla.Enabled = true;
                MessageBox.Show("Oyun bitdi! Yekun xal: " + xal);
            }
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            Yerlesdir(ulduz);
        }
    }
}
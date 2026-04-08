namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            progressBar1.Maximum = 100;
        }
        int wzrost = 0;
        int waga = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(Wzrosttext.Text, out double wzrost))
            {
                if (double.TryParse(textBox2.Text, out double waga))
                {
                    double bmi = waga / Math.Pow(wzrost, 2);
                    label3.Text = bmi.ToString("0:00");
                    progressBar1.Value = (int)bmi;
                }
                else
                {
                    MessageBox.Show("źle");
                }
            }
            else
            {
                MessageBox.Show("źle");
            }
        }
    }
}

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
                    if (bmi < 16.0)
                    {
                        progbmi.Text = "Wygłodzenie";
                    }
                    else if (bmi < 16.99)
                    {
                        progbmi.Text = "Wychudzenie";
                    }
                    else if (bmi < 18.49)
                    {
                        progbmi.Text = "Niedowaga";
                    }
                    else if (bmi < 24.99)
                    {
                        progbmi.Text = "Prawidłowa Waga";
                    }
                    else if (bmi < 29.99)
                    {
                        progbmi.Text = "Nadwaga";
                    }
                    else if (bmi < 34.99)
                    {
                        progbmi.Text = "Otyłość I Stopnia";
                    }
                    else if (bmi < 39.99)
                    {
                        progbmi.Text = "Otyłość II Stopnia";
                    }
                    else
                    {
                        progbmi.Text = "Otyłość III Stopnia";
                    }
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

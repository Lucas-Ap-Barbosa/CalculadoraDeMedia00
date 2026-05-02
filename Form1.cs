namespace CalculadoraDeMediasEE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnSemestral_Click(object sender, EventArgs e)
        {
            Calculadora calc = new Calculadora();

            if (!double.TryParse(txtNP1.Text, out double NP1) ||
                !double.TryParse(txtNP2.Text, out double NP2) ||
                !double.TryParse(txtPIM.Text, out double PIM))
            {
                MessageBox.Show("Digite apenas números válidos.");
                return;
            }

            if (NP1 < 0 || NP1 > 10 ||
                NP2 < 0 || NP2 > 10 ||
                PIM < 0 || PIM > 10)
            {
                MessageBox.Show("Digite apenas números válidos.");
                return;
            }

            calc.NP1 = Convert.ToDouble(txtNP1.Text);
            calc.NP2 = Convert.ToDouble(txtNP2.Text);
            calc.PIM = Convert.ToDouble(txtPIM.Text);

            double ms = calc.MediaSemestral();
            iblMS.Text = ms.ToString();

            string status = calc.StatusSemestral();
            iblStatus.Text = status;
            if (status == "Exame")
            {
                btnFinal.Enabled = true;
            }
            else
            {
                btnFinal.Enabled = false;
            }
            if (status == "Aprovado")
                iblStatus.ForeColor = Color.Green;
            else if (status == "Exame")
                iblStatus.ForeColor = Color.Orange;
            else
                iblStatus.ForeColor = Color.Red;
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            Calculadora calc = new Calculadora();

            if (!double.TryParse(txtExame.Text, out double exame))
            {
                MessageBox.Show("Digite uma nota válida para o exame.");
                return;
            }

            if (exame < 0 || exame > 10)
            {
                MessageBox.Show("Digite apenas números válidos.");
                return;
            }

                calc.NP1 = Convert.ToDouble(txtNP1.Text);
                calc.NP2 = Convert.ToDouble(txtNP2.Text);
                calc.PIM = Convert.ToDouble(txtPIM.Text);
                calc.Exame = Convert.ToDouble(txtExame.Text);

                double mf = calc.MediaFinal();
                IblMF.Text = mf.ToString();

                iblStatus.Text = calc.StatusFinal();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNP1.Text = "";
            txtNP2.Text = "";
            txtPIM.Text = "";
            txtExame.Text = "";

            iblMS.Text = "0";
            IblMF.Text = "0";
            iblStatus.Text = "Em andamento";

            btnFinal.Enabled = false;
        }
    }
}

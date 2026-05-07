namespace calcolatrice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n1, n2, somma;

            n1 = Convert.ToInt32(num1Txt.Text);
            n2 = Convert.ToInt32(num2Txt.Text);
            somma = n1 + n2;
            lblRis.Text = "Risultato: " + somma;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int n1, n2, sott;

            n1 = Convert.ToInt32(num1Txt.Text);
            n2 = Convert.ToInt32(num2Txt.Text);
            sott = n1 - n2;
            lblRis.Text = "Risultato: " + sott;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int n1, n2, molt;

            n1 = Convert.ToInt32(num1Txt.Text);
            n2 = Convert.ToInt32(num2Txt.Text);
            molt = n1 * n2;
            lblRis.Text = "Risultato: " + molt;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double n1, n2, div;

            n1 = Convert.ToInt32(num1Txt.Text);
            n2 = Convert.ToInt32(num2Txt.Text);
             
            if (n2 == 0)
            {
                lblRis.Text = "Risultato: impossibile";
            }
            else
            {
                div = n1 / n2;
                lblRis.Text = "Risultato: " + div;
            }
        }
    }
}

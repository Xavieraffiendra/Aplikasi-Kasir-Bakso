namespace Kasir_Bakso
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public void HitungTotal()
        {
            int hrgMakan = 0, hrgMinum = 0;

            int.TryParse(hrgmakan.Text, out hrgMakan);
            int.TryParse(hrgminum.Text, out hrgMinum);

            int total = hrgMakan + hrgMinum;
            boxtotal.Text = total.ToString();
        }

        private void menumakan_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (menumakan.SelectedIndex)
            {
                case 0: hrgmakan.Text = "11000"; break;
                case 1: hrgmakan.Text = "13000"; break;
                case 2: hrgmakan.Text = "13000"; break;
                case 3: hrgmakan.Text = "15000"; break;
                case 4: hrgmakan.Text = "17000"; break;
                case 5: hrgmakan.Text = "17000"; break;
                case 6: hrgmakan.Text = "19000"; break;
            }
            HitungTotal();
        }

        private void menuminum_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (menuminum.SelectedIndex)
            {
                case 0: hrgminum.Text = "6000"; break;
                case 1: hrgminum.Text = "5000"; break;
                case 2: hrgminum.Text = "4000"; break;
                case 3: hrgminum.Text = "3000"; break;
                case 4: hrgminum.Text = "7000"; break;
                case 5: hrgminum.Text = "6000"; break;
                case 6: hrgminum.Text = "8000"; break;
            }
            HitungTotal();
        }

        private void boxbayar_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void btnproses_Click(object sender, EventArgs e)
        {
            int bayar = 0, total = 0, kembali = 0;

            int.TryParse(boxtotal.Text, out total);
            int.TryParse(boxbayar.Text, out bayar);

            kembali = bayar - total;
            boxkembali.Text = kembali.ToString();

            MessageBox.Show(
                "Pesanan Anda:" +
                "\nMakanan : " + menumakan.Text + " - Rp" + hrgmakan.Text +
                "\nMinuman : " + menuminum.Text + " - Rp" + hrgminum.Text +
                "\nTotal   : Rp" + boxtotal.Text +
                "\nBayar   : Rp" + boxbayar.Text +
                "\nKembali : Rp" + boxkembali.Text
            );
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

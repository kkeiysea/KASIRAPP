using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KASIRAPP
{
    public partial class KasirForm : Form
    {
        public KasirForm()
        {
            InitializeComponent();
        }

        private void comboMakanan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboMakanan.Text == "Nasi Goreng") txtHargaMakanan.Text = "15000";
            else if (comboMakanan.Text == "Mie Ayam") txtHargaMakanan.Text = "12000";
            else if (comboMakanan.Text == "Sate Ayam") txtHargaMakanan.Text = "20000";

            HitungTotal();
        }

        private void comboMinuman_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboMinuman.Text == "Es Teh") txtHargaMinuman.Text = "5000";
            else if (comboMinuman.Text == "Jus Jeruk") txtHargaMinuman.Text = "7000";
            else if (comboMinuman.Text == "Kopi") txtHargaMinuman.Text = "8000";

            HitungTotal();
        }
        private void HitungTotal()
        {
            int hargaMakanan = txtHargaMakanan.Text == "" ? 0 : int.Parse(txtHargaMakanan.Text);
            int jumlahMakanan = (int)numMakanan.Value;
            int subMakanan = hargaMakanan * jumlahMakanan;
            txtSubMakanan.Text = subMakanan.ToString();

            int hargaMinuman = txtHargaMinuman.Text == "" ? 0 : int.Parse(txtHargaMinuman.Text);
            int jumlahMinuman = (int)numMinuman.Value;
            int subMinuman = hargaMinuman * jumlahMinuman;
            txtSubMinuman.Text = subMinuman.ToString();

            int total = subMakanan + subMinuman;
            txtTotal.Text = total.ToString();
        }

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            if (txtBayar.Text == "") { txtKembali.Text = "0"; return; }

            int total = int.Parse(txtTotal.Text == "" ? "0" : txtTotal.Text);
            int bayar = int.Parse(txtBayar.Text);
            int kembali = bayar - total;

            txtKembali.Text = kembali.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtKasir.Clear();
            comboMakanan.SelectedIndex = -1;
            comboMinuman.SelectedIndex = -1;
            txtHargaMakanan.Clear();
            txtHargaMinuman.Clear();
            numMakanan.Value = 0;
            numMinuman.Value = 0;
            txtSubMakanan.Clear();
            txtSubMinuman.Clear();
            txtTotal.Clear();
            txtBayar.Clear();
            txtKembali.Clear();
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            string struk =
        $"Kasir: {txtKasir.Text}\n" +
        $"Makanan: {comboMakanan.Text} x {numMakanan.Value} = {txtSubMakanan.Text}\n" +
        $"Minuman: {comboMinuman.Text} x {numMinuman.Value} = {txtSubMinuman.Text}\n" +
        $"--------------------------------\n" +
        $"Total: {txtTotal.Text}\n" +
        $"Bayar: {txtBayar.Text}\n" +
        $"Kembali: {txtKembali.Text}";

            MessageBox.Show(struk, "Struk Penjualan");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

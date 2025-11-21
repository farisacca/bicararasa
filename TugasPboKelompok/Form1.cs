using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;

namespace TugasPboKelompok
{
    public partial class Form1 : Form
    {
        private List<string> semuaPesanan = new List<string>();
        public Form1()
        {
            InitializeComponent();
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker1.Value = DateTime.Today;



        }

        Dictionary<string, int> menuHarga = new Dictionary<string, int>
        {
            {"Caffe Latte", 10000 },
            {"Ice Roast", 9000 },
            {"Netsle Milo", 8000 },
            {"Cappucino", 11000 },
            {"Creamy Bold Dalgona", 7000 }
        };

        private void btnHitung_Click(object sender, EventArgs e)
        {
            try
            {
                int totalAwal = 0;

                if (cbCaffe.Checked)
                    totalAwal += menuHarga["Caffe Latte"] * (string.IsNullOrEmpty(txtJumlah1.Text) ? 0 : Convert.ToInt32(txtJumlah1.Text));
                if (cbIce.Checked)
                    totalAwal += menuHarga["Ice Roast"] * (string.IsNullOrEmpty(txtJumlah2.Text) ? 0 : Convert.ToInt32(txtJumlah2.Text));
                if (cbNetsle.Checked)
                    totalAwal += menuHarga["Netsle Milo"] * (string.IsNullOrEmpty(txtJumlah3.Text) ? 0 : Convert.ToInt32(txtJumlah3.Text));
                if (cbCappucino.Checked)
                    totalAwal += menuHarga["Cappucino"] * (string.IsNullOrEmpty(txtJumlah4.Text) ? 0 : Convert.ToInt32(txtJumlah4.Text));
                if (cbCreamy.Checked)
                    totalAwal += menuHarga["Creamy Bold Dalgona"] * (string.IsNullOrEmpty(txtJumlah5.Text) ? 0 : Convert.ToInt32(txtJumlah5.Text));

                // Diskon
                double diskon = totalAwal > 50000 ? 0.10 : 0;
                int potongan = (int)(totalAwal * diskon);
                int totalBayarSetelahDiskon = totalAwal - potongan;

                txtHarga.Text = totalAwal.ToString();
                txtDiskon.Text = potongan.ToString();
                txtTotalBayar.Text = totalBayarSetelahDiskon.ToString();

                txtUangBayar.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }





        private void Daftar_Pesanan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Daftar_Pesanan.SelectedIndex == -1)
                return;

            string data = Daftar_Pesanan.SelectedItem.ToString();
            string[] bagian = data.Split('|');
            if (bagian.Length < 4) return;

            txtnama.Text = bagian[0].Trim();

            // Reset semua checkbox dan textbox jumlah
            cbCaffe.Checked = cbIce.Checked = cbNetsle.Checked = cbCappucino.Checked = cbCreamy.Checked = false;
            txtJumlah1.Clear(); txtJumlah2.Clear(); txtJumlah3.Clear(); txtJumlah4.Clear(); txtJumlah5.Clear();

            // Ambil bagian menu
            string menuStr = bagian[2].Trim();
            string[] semuaMenu = menuStr.Split(',');

            foreach (string item in semuaMenu)
            {
                string i = item.Trim();
                if (i.StartsWith("Caffe Latte")) { cbCaffe.Checked = true; txtJumlah1.Text = i.Replace("Caffe Latte x", ""); }
                else if (i.StartsWith("Ice Roast")) { cbIce.Checked = true; txtJumlah2.Text = i.Replace("Ice Roast x", ""); }
                else if (i.StartsWith("Netsle Milo")) { cbNetsle.Checked = true; txtJumlah3.Text = i.Replace("Netsle Milo x", ""); }
                else if (i.StartsWith("Cappucino")) { cbCappucino.Checked = true; txtJumlah4.Text = i.Replace("Cappucino x", ""); }
                else if (i.StartsWith("Creamy Bold Dalgona")) { cbCreamy.Checked = true; txtJumlah5.Text = i.Replace("Creamy Bold Dalgona x", ""); }
            }
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            string Nama = txtnama.Text.Trim();

            if (string.IsNullOrEmpty(Nama))
            {
                MessageBox.Show("Nama harus diisi", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string metode = rbCash.Checked ? "Cash" :
                            rbTransfer.Checked ? "Transfer" : "";

            if (string.IsNullOrEmpty(metode))
            {
                MessageBox.Show("Metode Pembayaran Harus dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Header struk
            string struk = "============  BICARA RASA ============\n" +
                           "Jl. Singaparna No. 04 RT 02 / RW 01\n" +
                           "--------------------------------------------------------\n" +
                           $"Nama Pembeli      : {txtnama.Text}\n" +
                           $"Tanggal Pembelian : {dateTimePicker1.MinDate = DateTime.Today}\n" +
                           "--------------------------------------------------------\n" +
                           $"{"Item",-25}    {"Qty",3}  {"Harga",10}\n";

            // Daftar pesanan
            if (cbCaffe.Checked)
            {
                int qty = Convert.ToInt32(txtJumlah1.Text);
                int harga = menuHarga["Caffe Latte"] * qty;
                struk += $"{"Caffe Latte",-25} {qty,3} Rp {harga,8}\n";
            }
            if (cbIce.Checked)
            {
                int qty = Convert.ToInt32(txtJumlah2.Text);
                int harga = menuHarga["Ice Roast"] * qty;
                struk += $"{"Ice Roast",-25} {qty,3} Rp {harga,8}\n";
            }
            if (cbNetsle.Checked)
            {
                int qty = Convert.ToInt32(txtJumlah3.Text);
                int harga = menuHarga["Netsle Milo"] * qty;
                struk += $"{"Netsle Milo",-25} {qty,3} Rp {harga,8}\n";
            }
            if (cbCappucino.Checked)
            {
                int qty = Convert.ToInt32(txtJumlah4.Text);
                int harga = menuHarga["Cappucino"] * qty;
                struk += $"{"Cappucino",-25} {qty,3} Rp {harga,8}\n";
            }
            if (cbCreamy.Checked)
            {
                int qty = Convert.ToInt32(txtJumlah5.Text);
                int harga = menuHarga["Creamy Bold Dalgona"] * qty;
                struk += $"{"Creamy Bold Dalgona",-25} {qty,3} Rp {harga,8}\n";
            }

            // Footer struk
            struk += "--------------------------------------------------------\n" +
                     $"{"Subtotal",-30} : Rp {txtHarga.Text}\n" +
                     $"{"Diskon",-30} : Rp {txtDiskon.Text}\n" +
                     $"{"Total Bayar",-30} : Rp {txtTotalBayar.Text}\n" +
                     "--------------------------------------------------------\n" +
                     $"Metode Bayar : {metode}\n" +
                     $"Uang Bayar   : Rp {txtUangBayar.Text}\n" +
                     $"Uang Kembali : Rp {txtUangKembali.Text}\n" +
                     "--------------------------------------------------------\n" +
                     "===== TERIMA KASIH ATAS PEMBELIAN ANDA! =====";

            MessageBox.Show(struk, "Struk Pembayaran");


        }

        private void txtUangBayar_TextChanged(object sender, EventArgs e)
        {

            try
            {
                // Pastikan textbox tidak kosong sebelum dihitung
                if (string.IsNullOrEmpty(txtUangBayar.Text) || string.IsNullOrEmpty(txtTotalBayar.Text))
                {
                    txtUangKembali.Text = "";
                    return;
                }

                int total = int.Parse(txtTotalBayar.Text);
                int bayar = int.Parse(txtUangBayar.Text);
                int kembalian = bayar - total;

                // Tampilkan hasil ke textbox kembalian
                txtUangKembali.Text = kembalian.ToString();

                // Biar tidak bisa diketik manual
                txtUangKembali.ReadOnly = true;
            }
            catch (Exception)
            {
                // Jika pengguna mengetik huruf atau karakter lain
                txtUangKembali.Text = "";
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {

            // Melepas event sementara untuk txtUangBayar supaya tidak memicu kalkulasi
            txtUangBayar.TextChanged -= txtUangBayar_TextChanged;

            // Bersihkan semua input
            txtnama.Clear();
            txtHarga.Clear();
            txtDiskon.Clear();
            txtTotalBayar.Clear();
            txtUangBayar.Clear();
            txtUangKembali.Clear();

            cbCaffe.Checked = cbIce.Checked = cbNetsle.Checked = cbCappucino.Checked = cbCreamy.Checked = false;
            txtJumlah1.Clear();
            txtJumlah2.Clear();
            txtJumlah3.Clear();
            txtJumlah4.Clear();
            txtJumlah5.Clear();

            rbCash.Checked = rbTransfer.Checked = false;
            dateTimePicker1.Value = DateTime.Now;

            // Kembalikan event handler
            txtUangBayar.TextChanged += txtUangBayar_TextChanged;

            // Fokus ke nama
            txtnama.Focus();

            // Bersihkan semua item di ListBox
            if (Daftar_Pesanan.Items.Count > 0)
            {
                Daftar_Pesanan.Items.Clear();
                MessageBox.Show("Semua pesanan berhasil dibatalkan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Tidak ada pesanan untuk dibatalkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Pesan tambahan bahwa form sudah bersih
            MessageBox.Show("Form berhasil dibersihkan!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }





        private void btnKeluar_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Apakah yakin anda mau keluar?", "Konfirmasi",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {


            string nama = txtnama.Text.Trim(); //mengambil text dri txtNAMA
            if (string.IsNullOrEmpty(nama)) //PESAN
            {
                MessageBox.Show("Nama harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //MENYIMPAN DAFTAR MENU YANG DIPILIH DAN MENGECEK SETIAP CB
            List<string> menuDipilih = new List<string>();
            if (cbCaffe.Checked && !string.IsNullOrEmpty(txtJumlah1.Text)) menuDipilih.Add($"Caffe Latte x{txtJumlah1.Text}");
            if (cbIce.Checked && !string.IsNullOrEmpty(txtJumlah2.Text)) menuDipilih.Add($"Ice Roast x{txtJumlah2.Text}");
            if (cbNetsle.Checked && !string.IsNullOrEmpty(txtJumlah3.Text)) menuDipilih.Add($"Netsle Milo x{txtJumlah3.Text}");
            if (cbCappucino.Checked && !string.IsNullOrEmpty(txtJumlah4.Text)) menuDipilih.Add($"Cappucino x{txtJumlah4.Text}");
            if (cbCreamy.Checked && !string.IsNullOrEmpty(txtJumlah5.Text)) menuDipilih.Add($"Creamy Bold Dalgona x{txtJumlah5.Text}");


            if (menuDipilih.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 menu dan isi jumlahnya!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int total = 0; //VARIABEL UNTUK MENYIMPAN TB
            //MENGHITUNG TOTAL HARGA
            if (cbCaffe.Checked) total += menuHarga["Caffe Latte"] * Convert.ToInt32(txtJumlah1.Text);
            if (cbIce.Checked) total += menuHarga["Ice Roast"] * Convert.ToInt32(txtJumlah2.Text);
            if (cbNetsle.Checked) total += menuHarga["Netsle Milo"] * Convert.ToInt32(txtJumlah3.Text);
            if (cbCappucino.Checked) total += menuHarga["Cappucino"] * Convert.ToInt32(txtJumlah4.Text);
            if (cbCreamy.Checked) total += menuHarga["Creamy Bold Dalgona"] * Convert.ToInt32(txtJumlah5.Text);

            //MENGAMBIL TANGGAL DARI DTP
            string tanggal = dateTimePicker1.Value.ToString("dddd, dd MMMM yyyy");
            //STRING GABUNGAN BERISI
            string dataPesanan = $"{nama} | {tanggal} | {string.Join(", ", menuDipilih)} | Total: Rp.{total:N0}";
            //MENAMBAH PESNAN KE LISTBOX
            Daftar_Pesanan.Items.Add(dataPesanan);
            semuaPesanan.Add(dataPesanan);

            // Reset input AGAR SIAP UBTUK ENTRI BARU
            txtnama.Clear(); txtJumlah1.Clear(); txtJumlah2.Clear(); txtJumlah3.Clear(); txtJumlah4.Clear(); txtJumlah5.Clear();
            cbCaffe.Checked = cbIce.Checked = cbNetsle.Checked = cbCappucino.Checked = cbCreamy.Checked = false;
            txtHarga.Text = txtDiskon.Text = txtTotalBayar.Text = txtUangBayar.Text = txtUangKembali.Text = "";
            txtnama.Focus();
        }





        private void btnEdit_Click(object sender, EventArgs e)
        {
            //MENGECEK APAKAH ADA ITEM YANG DIPILIH
            if (Daftar_Pesanan.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih pesanan yang ingin diedit terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Reset field perhitungan tapi tetap simpan checkbox & jumlah
            txtHarga.Text = "";
            txtDiskon.Text = "";
            txtTotalBayar.Text = "";
            txtUangBayar.Text = "";
            txtUangKembali.Text = "";
            //PESAN  UNTUK MELAKUKAN PROSES EDIT
            MessageBox.Show("Silakan edit menu/jumlah, lalu klik Hitung untuk menghitung ulang total, kemudian klik Update untuk menyimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (Daftar_Pesanan.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih pesanan yang ingin dihapus terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //UNTUK MENGECEK YANG DI PILIH

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah anda yakin ingin menghapus pesanan ini?",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //UNTUK MENAMPILKAN KOTAK KONFIRMASI (YES/NO)

            if (konfirmasi == DialogResult.Yes)
            {
                Daftar_Pesanan.Items.RemoveAt(Daftar_Pesanan.SelectedIndex);
                semuaPesanan = Daftar_Pesanan.Items.Cast<string>().ToList();
                MessageBox.Show("Pesanan berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {

            string keyword = txtCari.Text.Trim().ToUpper();
            Daftar_Pesanan.Items.Clear();

            if (string.IsNullOrEmpty(keyword))
            {
                foreach (string item in semuaPesanan)
                    Daftar_Pesanan.Items.Add(item);
                return;
            }

            bool ditemukan = false;

            foreach (string item in semuaPesanan)
            {
                if (item.ToUpper().Contains(keyword))
                {
                    Daftar_Pesanan.Items.Add(item);
                    ditemukan = true;
                }
            }

            if (!ditemukan)
            {
                MessageBox.Show("Data tidak ditemukan untuk kata kunci: " + txtCari.Text,
                                "Hasil Pencarian", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBatalCari_Click(object sender, EventArgs e)
        {

            txtCari.Clear();
            Daftar_Pesanan.Items.Clear();

            foreach (string item in semuaPesanan)
                Daftar_Pesanan.Items.Add(item);

            txtCari.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //MENGECEK APAKAH USER MEMILIH PESANAN DI LISTBOX
            if (Daftar_Pesanan.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih pesanan yang ingin diupdate!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //MENGECEK APAKAH NAMA PEMBELI DISI
            string nama = txtnama.Text.Trim();
            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama pembeli tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //LIST BARU UNTUK MENMPUNG MENU HASIL EDIT DN SIAPKAN VARIABEL TB
            List<string> menuDipilih = new List<string>();
            int total = 0;
            //KALAU CB DI AKTFIKAN DAN JUMLAH DIISI AKAN D TAMBHKAN KE LIST MENU
            if (cbCaffe.Checked && !string.IsNullOrEmpty(txtJumlah1.Text))
            {
                int jumlah = Convert.ToInt32(txtJumlah1.Text);
                menuDipilih.Add($"Caffe Latte x{jumlah}");
                total += menuHarga["Caffe Latte"] * jumlah;
            }
            if (cbIce.Checked && !string.IsNullOrEmpty(txtJumlah2.Text))
            {
                int jumlah = Convert.ToInt32(txtJumlah2.Text);
                menuDipilih.Add($"Ice Roast x{jumlah}");
                total += menuHarga["Ice Roast"] * jumlah;
            }
            if (cbNetsle.Checked && !string.IsNullOrEmpty(txtJumlah3.Text))
            {
                int jumlah = Convert.ToInt32(txtJumlah3.Text);
                menuDipilih.Add($"Netsle Milo x{jumlah}");
                total += menuHarga["Netsle Milo"] * jumlah;
            }
            if (cbCappucino.Checked && !string.IsNullOrEmpty(txtJumlah4.Text))
            {
                int jumlah = Convert.ToInt32(txtJumlah4.Text);
                menuDipilih.Add($"Cappucino x{jumlah}");
                total += menuHarga["Cappucino"] * jumlah;
            }
            if (cbCreamy.Checked && !string.IsNullOrEmpty(txtJumlah5.Text))
            {
                int jumlah = Convert.ToInt32(txtJumlah5.Text);
                menuDipilih.Add($"Creamy Bold Dalgona x{jumlah}");
                total += menuHarga["Creamy Bold Dalgona"] * jumlah;
            }
            // USER TIDAK MENGHAPUS SEMUA PILIHAN MENU
            if (menuDipilih.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 menu dengan jumlah valid!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //STRING BARU 
            string tanggal = dateTimePicker1.Value.ToString("dddd, dd MMMM yyyy");
            string dataBaru = $"{nama} | {tanggal} | {string.Join(", ", menuDipilih)} | Total: Rp.{total:N0}";
            //MENGGANTI ITEM LAMA DGN YANG BARU
            Daftar_Pesanan.Items[Daftar_Pesanan.SelectedIndex] = dataBaru;
            semuaPesanan = Daftar_Pesanan.Items.Cast<string>().ToList();

            MessageBox.Show("Pesanan berhasil diupdate!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset perhitungan setelah update
            txtHarga.Text = txtDiskon.Text = txtTotalBayar.Text = txtUangBayar.Text = txtUangKembali.Text = "";
        }

        private void txtJumlah1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtJumlah1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // hanya boleh angka dan tombol backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // blok input selain angka
                MessageBox.Show("Kolom jumlah hanya boleh angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtJumlah2_KeyPress(object sender, KeyPressEventArgs e)
        {
            // hanya boleh angka dan tombol backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // blok input selain angka
                MessageBox.Show("Kolom jumlah hanya boleh angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtJumlah3_KeyPress(object sender, KeyPressEventArgs e)
        {
            // hanya boleh angka dan tombol backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // blok input selain angka
                MessageBox.Show("Kolom jumlah hanya boleh angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtJumlah4_KeyPress(object sender, KeyPressEventArgs e)
        {
            // hanya boleh angka dan tombol backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // blok input selain angka
                MessageBox.Show("Kolom jumlah hanya boleh angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtJumlah5_KeyPress(object sender, KeyPressEventArgs e)
        {
            // hanya boleh angka dan tombol backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // blok input selain angka
                MessageBox.Show("Kolom jumlah hanya boleh angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void rbQris_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value < DateTime.Today)
            {
                dateTimePicker1.Value = DateTime.Today;
            }
        }
        private void dateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value < DateTime.Today)
            {
                MessageBox.Show("Tanggal sebelum hari ini tidak dapat dipilih!",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                dateTimePicker1.Value = DateTime.Today; // reset langsung
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker1.MaxDate = DateTime.Today;
            dateTimePicker1.Value = DateTime.Today;
        }

        private void rbTransfer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTransfer.Checked)
            {
                txtUangBayar.Text = "";
                txtUangBayar.ReadOnly = true;

                // Total bayar diambil dari textbox
                if (!string.IsNullOrEmpty(txtTotalBayar.Text))
                {
                    txtUangKembali.Text = "";  // Karena transfer tidak ada kembalian
                }

            }
        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {

        }
    }


}
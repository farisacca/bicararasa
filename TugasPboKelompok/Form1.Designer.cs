namespace TugasPboKelompok
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            txtnama = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            cbCaffe = new CheckBox();
            cbIce = new CheckBox();
            cbNetsle = new CheckBox();
            cbCappucino = new CheckBox();
            cbCreamy = new CheckBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtJumlah1 = new TextBox();
            txtJumlah2 = new TextBox();
            txtJumlah3 = new TextBox();
            txtJumlah4 = new TextBox();
            txtJumlah5 = new TextBox();
            label12 = new Label();
            txtHarga = new TextBox();
            label13 = new Label();
            label14 = new Label();
            txtDiskon = new TextBox();
            txtTotalBayar = new TextBox();
            btnHitung = new Button();
            btnTampil = new Button();
            btnEdit = new Button();
            label15 = new Label();
            txtCari = new TextBox();
            btnCari = new Button();
            btnBatalCari = new Button();
            groupBox1 = new GroupBox();
            Daftar_Pesanan = new ListBox();
            btnHapus = new Button();
            label16 = new Label();
            label17 = new Label();
            txtUangBayar = new TextBox();
            txtUangKembali = new TextBox();
            btnTambah = new Button();
            btnBatal = new Button();
            btnKeluar = new Button();
            label18 = new Label();
            rbCash = new RadioButton();
            rbTransfer = new RadioButton();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(504, 28);
            label1.Name = "label1";
            label1.Size = new Size(363, 53);
            label1.TabIndex = 1;
            label1.Text = "BICARA RASA";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(369, -1);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(140, 138);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 163);
            label2.Name = "label2";
            label2.Size = new Size(126, 22);
            label2.TabIndex = 3;
            label2.Text = "Nama Pembeli";
            // 
            // txtnama
            // 
            txtnama.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtnama.Location = new Point(194, 160);
            txtnama.Margin = new Padding(3, 2, 3, 2);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(150, 30);
            txtnama.TabIndex = 4;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Enabled = false;
            dateTimePicker1.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(194, 208);
            dateTimePicker1.Margin = new Padding(3, 2, 3, 2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(300, 30);
            dateTimePicker1.TabIndex = 5;
            dateTimePicker1.CloseUp += dateTimePicker1_ValueChanged;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 214);
            label3.Name = "label3";
            label3.Size = new Size(160, 22);
            label3.TabIndex = 6;
            label3.Text = "Tanggal Pembelian";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(82, 266);
            label4.Name = "label4";
            label4.Size = new Size(103, 22);
            label4.TabIndex = 7;
            label4.Text = "Menu Coffe";
            // 
            // cbCaffe
            // 
            cbCaffe.AutoSize = true;
            cbCaffe.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCaffe.Location = new Point(64, 319);
            cbCaffe.Margin = new Padding(3, 2, 3, 2);
            cbCaffe.Name = "cbCaffe";
            cbCaffe.Size = new Size(123, 26);
            cbCaffe.TabIndex = 8;
            cbCaffe.Text = "Caffe Latte";
            cbCaffe.UseVisualStyleBackColor = true;
            // 
            // cbIce
            // 
            cbIce.AutoSize = true;
            cbIce.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbIce.Location = new Point(64, 349);
            cbIce.Margin = new Padding(3, 2, 3, 2);
            cbIce.Name = "cbIce";
            cbIce.Size = new Size(110, 26);
            cbIce.TabIndex = 9;
            cbIce.Text = "Ice Roast";
            cbIce.UseVisualStyleBackColor = true;
            // 
            // cbNetsle
            // 
            cbNetsle.AutoSize = true;
            cbNetsle.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbNetsle.Location = new Point(64, 386);
            cbNetsle.Margin = new Padding(3, 2, 3, 2);
            cbNetsle.Name = "cbNetsle";
            cbNetsle.Size = new Size(131, 26);
            cbNetsle.TabIndex = 10;
            cbNetsle.Text = "Netsle Milo";
            cbNetsle.UseVisualStyleBackColor = true;
            // 
            // cbCappucino
            // 
            cbCappucino.AutoSize = true;
            cbCappucino.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCappucino.Location = new Point(64, 421);
            cbCappucino.Margin = new Padding(3, 2, 3, 2);
            cbCappucino.Name = "cbCappucino";
            cbCappucino.Size = new Size(121, 26);
            cbCappucino.TabIndex = 11;
            cbCappucino.Text = "Cappucino";
            cbCappucino.UseVisualStyleBackColor = true;
            // 
            // cbCreamy
            // 
            cbCreamy.AutoSize = true;
            cbCreamy.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCreamy.Location = new Point(64, 456);
            cbCreamy.Margin = new Padding(3, 2, 3, 2);
            cbCreamy.Name = "cbCreamy";
            cbCreamy.Size = new Size(212, 26);
            cbCreamy.TabIndex = 12;
            cbCreamy.Text = "Creamy Bold Dalgona";
            cbCreamy.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(296, 266);
            label5.Name = "label5";
            label5.Size = new Size(58, 22);
            label5.TabIndex = 13;
            label5.Text = "Harga";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(286, 319);
            label6.Name = "label6";
            label6.Size = new Size(98, 22);
            label6.TabIndex = 14;
            label6.Text = "Rp. 10.000";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(286, 353);
            label7.Name = "label7";
            label7.Size = new Size(88, 22);
            label7.TabIndex = 15;
            label7.Text = "Rp. 9.000";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(286, 387);
            label8.Name = "label8";
            label8.Size = new Size(88, 22);
            label8.TabIndex = 16;
            label8.Text = "Rp. 8.000";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(286, 422);
            label9.Name = "label9";
            label9.Size = new Size(97, 22);
            label9.TabIndex = 17;
            label9.Text = "Rp. 11.000";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(286, 460);
            label10.Name = "label10";
            label10.Size = new Size(88, 22);
            label10.TabIndex = 18;
            label10.Text = "Rp. 7.000";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(493, 266);
            label11.Name = "label11";
            label11.Size = new Size(65, 22);
            label11.TabIndex = 19;
            label11.Text = "Jumlah";
            // 
            // txtJumlah1
            // 
            txtJumlah1.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJumlah1.Location = new Point(460, 311);
            txtJumlah1.Margin = new Padding(3, 2, 3, 2);
            txtJumlah1.Name = "txtJumlah1";
            txtJumlah1.Size = new Size(150, 30);
            txtJumlah1.TabIndex = 20;
            txtJumlah1.TextChanged += txtJumlah1_TextChanged;
            txtJumlah1.KeyPress += txtJumlah1_KeyPress;
            // 
            // txtJumlah2
            // 
            txtJumlah2.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJumlah2.Location = new Point(460, 345);
            txtJumlah2.Margin = new Padding(3, 2, 3, 2);
            txtJumlah2.Name = "txtJumlah2";
            txtJumlah2.Size = new Size(150, 30);
            txtJumlah2.TabIndex = 21;
            txtJumlah2.KeyPress += txtJumlah2_KeyPress;
            // 
            // txtJumlah3
            // 
            txtJumlah3.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJumlah3.Location = new Point(460, 379);
            txtJumlah3.Margin = new Padding(3, 2, 3, 2);
            txtJumlah3.Name = "txtJumlah3";
            txtJumlah3.Size = new Size(150, 30);
            txtJumlah3.TabIndex = 22;
            txtJumlah3.KeyPress += txtJumlah3_KeyPress;
            // 
            // txtJumlah4
            // 
            txtJumlah4.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJumlah4.Location = new Point(460, 419);
            txtJumlah4.Margin = new Padding(3, 2, 3, 2);
            txtJumlah4.Name = "txtJumlah4";
            txtJumlah4.Size = new Size(150, 30);
            txtJumlah4.TabIndex = 23;
            txtJumlah4.KeyPress += txtJumlah4_KeyPress;
            // 
            // txtJumlah5
            // 
            txtJumlah5.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJumlah5.Location = new Point(460, 457);
            txtJumlah5.Margin = new Padding(3, 2, 3, 2);
            txtJumlah5.Name = "txtJumlah5";
            txtJumlah5.Size = new Size(150, 30);
            txtJumlah5.TabIndex = 24;
            txtJumlah5.KeyPress += txtJumlah5_KeyPress;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(16, 499);
            label12.Name = "label12";
            label12.Size = new Size(75, 22);
            label12.TabIndex = 25;
            label12.Text = "Subtotal";
            // 
            // txtHarga
            // 
            txtHarga.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHarga.Location = new Point(215, 499);
            txtHarga.Margin = new Padding(3, 2, 3, 2);
            txtHarga.Name = "txtHarga";
            txtHarga.ReadOnly = true;
            txtHarga.Size = new Size(150, 30);
            txtHarga.TabIndex = 26;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(17, 538);
            label13.Name = "label13";
            label13.Size = new Size(66, 22);
            label13.TabIndex = 27;
            label13.Text = "Diskon";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(16, 580);
            label14.Name = "label14";
            label14.Size = new Size(103, 22);
            label14.TabIndex = 28;
            label14.Text = "Total Bayar";
            // 
            // txtDiskon
            // 
            txtDiskon.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiskon.Location = new Point(215, 538);
            txtDiskon.Margin = new Padding(3, 2, 3, 2);
            txtDiskon.Name = "txtDiskon";
            txtDiskon.ReadOnly = true;
            txtDiskon.Size = new Size(150, 30);
            txtDiskon.TabIndex = 29;
            // 
            // txtTotalBayar
            // 
            txtTotalBayar.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotalBayar.Location = new Point(215, 580);
            txtTotalBayar.Margin = new Padding(3, 2, 3, 2);
            txtTotalBayar.Name = "txtTotalBayar";
            txtTotalBayar.ReadOnly = true;
            txtTotalBayar.Size = new Size(150, 30);
            txtTotalBayar.TabIndex = 30;
            // 
            // btnHitung
            // 
            btnHitung.BackColor = Color.FromArgb(255, 224, 192);
            btnHitung.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHitung.Location = new Point(225, 756);
            btnHitung.Margin = new Padding(3, 2, 3, 2);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(86, 48);
            btnHitung.TabIndex = 31;
            btnHitung.Text = "Hitung";
            btnHitung.UseVisualStyleBackColor = false;
            btnHitung.Click += btnHitung_Click;
            // 
            // btnTampil
            // 
            btnTampil.BackColor = Color.FromArgb(255, 224, 192);
            btnTampil.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTampil.Location = new Point(330, 756);
            btnTampil.Margin = new Padding(3, 2, 3, 2);
            btnTampil.Name = "btnTampil";
            btnTampil.Size = new Size(89, 48);
            btnTampil.TabIndex = 32;
            btnTampil.Text = "Tampil";
            btnTampil.UseVisualStyleBackColor = false;
            btnTampil.Click += btnTampil_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 224, 192);
            btnEdit.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(918, 499);
            btnEdit.Margin = new Padding(3, 2, 3, 2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(111, 34);
            btnEdit.TabIndex = 33;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(735, 166);
            label15.Name = "label15";
            label15.Size = new Size(114, 22);
            label15.TabIndex = 34;
            label15.Text = "Cari Pesanan";
            // 
            // txtCari
            // 
            txtCari.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCari.Location = new Point(879, 163);
            txtCari.Margin = new Padding(3, 2, 3, 2);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(150, 30);
            txtCari.TabIndex = 35;
            // 
            // btnCari
            // 
            btnCari.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCari.Location = new Point(1065, 163);
            btnCari.Margin = new Padding(3, 2, 3, 2);
            btnCari.Name = "btnCari";
            btnCari.Size = new Size(83, 34);
            btnCari.TabIndex = 36;
            btnCari.Text = "Cari\r\n";
            btnCari.UseVisualStyleBackColor = true;
            btnCari.Click += btnCari_Click;
            // 
            // btnBatalCari
            // 
            btnBatalCari.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBatalCari.Location = new Point(1154, 163);
            btnBatalCari.Margin = new Padding(3, 2, 3, 2);
            btnBatalCari.Name = "btnBatalCari";
            btnBatalCari.Size = new Size(111, 34);
            btnBatalCari.TabIndex = 37;
            btnBatalCari.Text = "Batal Cari";
            btnBatalCari.UseVisualStyleBackColor = true;
            btnBatalCari.Click += btnBatalCari_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Daftar_Pesanan);
            groupBox1.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(762, 214);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(503, 253);
            groupBox1.TabIndex = 38;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data Pesanan";
            // 
            // Daftar_Pesanan
            // 
            Daftar_Pesanan.FormattingEnabled = true;
            Daftar_Pesanan.ItemHeight = 22;
            Daftar_Pesanan.Location = new Point(16, 43);
            Daftar_Pesanan.Margin = new Padding(3, 2, 3, 2);
            Daftar_Pesanan.Name = "Daftar_Pesanan";
            Daftar_Pesanan.Size = new Size(472, 180);
            Daftar_Pesanan.TabIndex = 0;
            Daftar_Pesanan.SelectedIndexChanged += Daftar_Pesanan_SelectedIndexChanged;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.FromArgb(255, 224, 192);
            btnHapus.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHapus.Location = new Point(1154, 499);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(112, 34);
            btnHapus.TabIndex = 39;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(17, 671);
            label16.Name = "label16";
            label16.Size = new Size(102, 22);
            label16.TabIndex = 40;
            label16.Text = "Uang Bayar";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(17, 709);
            label17.Name = "label17";
            label17.Size = new Size(123, 22);
            label17.TabIndex = 41;
            label17.Text = "Uang Kembali";
            // 
            // txtUangBayar
            // 
            txtUangBayar.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUangBayar.Location = new Point(215, 667);
            txtUangBayar.Name = "txtUangBayar";
            txtUangBayar.Size = new Size(150, 30);
            txtUangBayar.TabIndex = 42;
            txtUangBayar.TextChanged += txtUangBayar_TextChanged;
            // 
            // txtUangKembali
            // 
            txtUangKembali.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUangKembali.Location = new Point(215, 706);
            txtUangKembali.Name = "txtUangKembali";
            txtUangKembali.Size = new Size(150, 30);
            txtUangKembali.TabIndex = 43;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.FromArgb(255, 224, 192);
            btnTambah.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTambah.Location = new Point(762, 495);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(102, 34);
            btnTambah.TabIndex = 44;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = Color.FromArgb(255, 224, 192);
            btnBatal.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBatal.Location = new Point(944, 720);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(112, 44);
            btnBatal.TabIndex = 45;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnKeluar
            // 
            btnKeluar.BackColor = Color.FromArgb(255, 224, 192);
            btnKeluar.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKeluar.Location = new Point(1076, 720);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(112, 44);
            btnKeluar.TabIndex = 46;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = false;
            btnKeluar.Click += btnKeluar_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(17, 626);
            label18.Name = "label18";
            label18.Size = new Size(171, 22);
            label18.TabIndex = 47;
            label18.Text = "Metode Pembayaran";
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbCash.Location = new Point(215, 624);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(74, 26);
            rbCash.TabIndex = 48;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            rbCash.UseVisualStyleBackColor = true;
            rbCash.CheckedChanged += rbCash_CheckedChanged;
            // 
            // rbTransfer
            // 
            rbTransfer.AutoSize = true;
            rbTransfer.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTransfer.Location = new Point(296, 624);
            rbTransfer.Name = "rbTransfer";
            rbTransfer.Size = new Size(101, 26);
            rbTransfer.TabIndex = 49;
            rbTransfer.TabStop = true;
            rbTransfer.Text = "Transfer";
            rbTransfer.UseVisualStyleBackColor = true;
            rbTransfer.CheckedChanged += rbTransfer_CheckedChanged;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 224, 192);
            btnUpdate.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(1036, 499);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 50;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(35F, 53F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1293, 815);
            Controls.Add(btnUpdate);
            Controls.Add(rbTransfer);
            Controls.Add(rbCash);
            Controls.Add(label18);
            Controls.Add(btnKeluar);
            Controls.Add(btnBatal);
            Controls.Add(btnTambah);
            Controls.Add(txtUangKembali);
            Controls.Add(txtUangBayar);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(btnHapus);
            Controls.Add(groupBox1);
            Controls.Add(btnBatalCari);
            Controls.Add(btnCari);
            Controls.Add(txtCari);
            Controls.Add(label15);
            Controls.Add(btnEdit);
            Controls.Add(btnTampil);
            Controls.Add(btnHitung);
            Controls.Add(txtTotalBayar);
            Controls.Add(txtDiskon);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(txtHarga);
            Controls.Add(label12);
            Controls.Add(txtJumlah5);
            Controls.Add(txtJumlah4);
            Controls.Add(txtJumlah3);
            Controls.Add(txtJumlah2);
            Controls.Add(txtJumlah1);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cbCreamy);
            Controls.Add(cbCappucino);
            Controls.Add(cbNetsle);
            Controls.Add(cbIce);
            Controls.Add(cbCaffe);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtnama);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Font = new Font("Castellar", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(10, 5, 10, 5);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox txtnama;
        private DateTimePicker dateTimePicker1;
        private Label label3;
        private Label label4;
        private CheckBox cbCaffe;
        private CheckBox cbIce;
        private CheckBox cbNetsle;
        private CheckBox cbCappucino;
        private CheckBox cbCreamy;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtJumlah1;
        private TextBox txtJumlah2;
        private TextBox txtJumlah3;
        private TextBox txtJumlah4;
        private TextBox txtJumlah5;
        private Label label12;
        private TextBox txtHarga;
        private Label label13;
        private Label label14;
        private TextBox txtDiskon;
        private TextBox txtTotalBayar;
        private Button btnHitung;
        private Button btnTampil;
        private Button btnEdit;
        private Label label15;
        private TextBox txtCari;
        private Button btnCari;
        private Button btnBatalCari;
        private GroupBox groupBox1;
        private ListBox Daftar_Pesanan;
        private Button btnHapus;
        private Label label16;
        private Label label17;
        private TextBox txtUangBayar;
        private TextBox txtUangKembali;
        private Button btnTambah;
        private Button btnBatal;
        private Button btnKeluar;
        private Label label18;
        private RadioButton rbCash;
        private RadioButton rbTransfer;
        private Button btnUpdate;
    }
}

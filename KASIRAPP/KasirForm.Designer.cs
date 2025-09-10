namespace KASIRAPP
{
    partial class KasirForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblKasir = new Label();
            txtKasir = new TextBox();
            lblMakanan = new Label();
            comboMakanan = new ComboBox();
            lblHargaMakanan = new Label();
            txtHargaMakanan = new TextBox();
            lblJumlahMakanan = new Label();
            numMakanan = new NumericUpDown();
            lblSubMakanan = new Label();
            txtSubMakanan = new TextBox();
            lblMinuman = new Label();
            comboMinuman = new ComboBox();
            lblHargaMinuman = new Label();
            txtHargaMinuman = new TextBox();
            lblJumlahMinuman = new Label();
            numMinuman = new NumericUpDown();
            lblSubMinuman = new Label();
            txtSubMinuman = new TextBox();
            lblTotal = new Label();
            txtTotal = new TextBox();
            lblBayar = new Label();
            txtBayar = new TextBox();
            lblKembali = new Label();
            txtKembali = new TextBox();
            btnClear = new Button();
            btnProses = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)numMakanan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinuman).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(320, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(388, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Aplikasi Kasir Sederhana";
            // 
            // lblKasir
            // 
            lblKasir.AutoSize = true;
            lblKasir.Location = new Point(40, 80);
            lblKasir.Name = "lblKasir";
            lblKasir.Size = new Size(101, 25);
            lblKasir.TabIndex = 1;
            lblKasir.Text = "Nama Kasir";
            // 
            // txtKasir
            // 
            txtKasir.Location = new Point(150, 76);
            txtKasir.Name = "txtKasir";
            txtKasir.Size = new Size(300, 31);
            txtKasir.TabIndex = 2;
            // 
            // lblMakanan
            // 
            lblMakanan.AutoSize = true;
            lblMakanan.Location = new Point(40, 130);
            lblMakanan.Name = "lblMakanan";
            lblMakanan.Size = new Size(84, 25);
            lblMakanan.TabIndex = 3;
            lblMakanan.Text = "Makanan";
            // 
            // comboMakanan
            // 
            comboMakanan.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMakanan.FormattingEnabled = true;
            comboMakanan.Items.AddRange(new object[] { "Nasi Goreng", "Mie Ayam", "Sate Ayam" });
            comboMakanan.Location = new Point(150, 126);
            comboMakanan.Name = "comboMakanan";
            comboMakanan.Size = new Size(260, 33);
            comboMakanan.TabIndex = 4;
            comboMakanan.SelectedIndexChanged += comboMakanan_SelectedIndexChanged;
            // 
            // lblHargaMakanan
            // 
            lblHargaMakanan.AutoSize = true;
            lblHargaMakanan.Location = new Point(425, 126);
            lblHargaMakanan.Name = "lblHargaMakanan";
            lblHargaMakanan.Size = new Size(60, 25);
            lblHargaMakanan.TabIndex = 5;
            lblHargaMakanan.Text = "Harga";
            // 
            // txtHargaMakanan
            // 
            txtHargaMakanan.Location = new Point(500, 126);
            txtHargaMakanan.Name = "txtHargaMakanan";
            txtHargaMakanan.ReadOnly = true;
            txtHargaMakanan.Size = new Size(120, 31);
            txtHargaMakanan.TabIndex = 6;
            txtHargaMakanan.TextAlign = HorizontalAlignment.Right;
            // 
            // lblJumlahMakanan
            // 
            lblJumlahMakanan.AutoSize = true;
            lblJumlahMakanan.Location = new Point(640, 130);
            lblJumlahMakanan.Name = "lblJumlahMakanan";
            lblJumlahMakanan.Size = new Size(67, 25);
            lblJumlahMakanan.TabIndex = 7;
            lblJumlahMakanan.Text = "Jumlah";
            // 
            // numMakanan
            // 
            numMakanan.Location = new Point(715, 126);
            numMakanan.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numMakanan.Name = "numMakanan";
            numMakanan.Size = new Size(80, 31);
            numMakanan.TabIndex = 8;
            // 
            // lblSubMakanan
            // 
            lblSubMakanan.AutoSize = true;
            lblSubMakanan.Location = new Point(810, 130);
            lblSubMakanan.Name = "lblSubMakanan";
            lblSubMakanan.Size = new Size(79, 25);
            lblSubMakanan.TabIndex = 9;
            lblSubMakanan.Text = "Subtotal";
            // 
            // txtSubMakanan
            // 
            txtSubMakanan.Location = new Point(909, 126);
            txtSubMakanan.Name = "txtSubMakanan";
            txtSubMakanan.ReadOnly = true;
            txtSubMakanan.Size = new Size(120, 31);
            txtSubMakanan.TabIndex = 10;
            txtSubMakanan.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMinuman
            // 
            lblMinuman.AutoSize = true;
            lblMinuman.Location = new Point(40, 190);
            lblMinuman.Name = "lblMinuman";
            lblMinuman.Size = new Size(87, 25);
            lblMinuman.TabIndex = 11;
            lblMinuman.Text = "Minuman";
            // 
            // comboMinuman
            // 
            comboMinuman.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMinuman.FormattingEnabled = true;
            comboMinuman.Items.AddRange(new object[] { "Jus Jeruk", "Kopi" });
            comboMinuman.Location = new Point(150, 186);
            comboMinuman.Name = "comboMinuman";
            comboMinuman.Size = new Size(260, 33);
            comboMinuman.TabIndex = 12;
            comboMinuman.SelectedIndexChanged += comboMinuman_SelectedIndexChanged;
            // 
            // lblHargaMinuman
            // 
            lblHargaMinuman.AutoSize = true;
            lblHargaMinuman.Location = new Point(425, 190);
            lblHargaMinuman.Name = "lblHargaMinuman";
            lblHargaMinuman.Size = new Size(60, 25);
            lblHargaMinuman.TabIndex = 13;
            lblHargaMinuman.Text = "Harga";
            // 
            // txtHargaMinuman
            // 
            txtHargaMinuman.Location = new Point(500, 186);
            txtHargaMinuman.Name = "txtHargaMinuman";
            txtHargaMinuman.ReadOnly = true;
            txtHargaMinuman.Size = new Size(120, 31);
            txtHargaMinuman.TabIndex = 14;
            txtHargaMinuman.TextAlign = HorizontalAlignment.Right;
            // 
            // lblJumlahMinuman
            // 
            lblJumlahMinuman.AutoSize = true;
            lblJumlahMinuman.Location = new Point(640, 190);
            lblJumlahMinuman.Name = "lblJumlahMinuman";
            lblJumlahMinuman.Size = new Size(67, 25);
            lblJumlahMinuman.TabIndex = 15;
            lblJumlahMinuman.Text = "Jumlah";
            // 
            // numMinuman
            // 
            numMinuman.Location = new Point(715, 186);
            numMinuman.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numMinuman.Name = "numMinuman";
            numMinuman.Size = new Size(80, 31);
            numMinuman.TabIndex = 16;
            // 
            // lblSubMinuman
            // 
            lblSubMinuman.AutoSize = true;
            lblSubMinuman.Location = new Point(810, 190);
            lblSubMinuman.Name = "lblSubMinuman";
            lblSubMinuman.Size = new Size(79, 25);
            lblSubMinuman.TabIndex = 17;
            lblSubMinuman.Text = "Subtotal";
            // 
            // txtSubMinuman
            // 
            txtSubMinuman.Location = new Point(909, 186);
            txtSubMinuman.Name = "txtSubMinuman";
            txtSubMinuman.ReadOnly = true;
            txtSubMinuman.Size = new Size(120, 31);
            txtSubMinuman.TabIndex = 18;
            txtSubMinuman.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(40, 260);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 28);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "Total";
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTotal.Location = new Point(140, 256);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(300, 37);
            txtTotal.TabIndex = 20;
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // lblBayar
            // 
            lblBayar.AutoSize = true;
            lblBayar.Location = new Point(40, 320);
            lblBayar.Name = "lblBayar";
            lblBayar.Size = new Size(55, 25);
            lblBayar.TabIndex = 21;
            lblBayar.Text = "Bayar";
            // 
            // txtBayar
            // 
            txtBayar.Location = new Point(140, 316);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(300, 31);
            txtBayar.TabIndex = 22;
            txtBayar.TextAlign = HorizontalAlignment.Right;
            txtBayar.TextChanged += txtBayar_TextChanged;
            // 
            // lblKembali
            // 
            lblKembali.AutoSize = true;
            lblKembali.Location = new Point(40, 360);
            lblKembali.Name = "lblKembali";
            lblKembali.Size = new Size(75, 25);
            lblKembali.TabIndex = 23;
            lblKembali.Text = "Kembali";
            // 
            // txtKembali
            // 
            txtKembali.Location = new Point(140, 356);
            txtKembali.Name = "txtKembali";
            txtKembali.ReadOnly = true;
            txtKembali.Size = new Size(300, 31);
            txtKembali.TabIndex = 24;
            txtKembali.TextAlign = HorizontalAlignment.Right;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(180, 450);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 42);
            btnClear.TabIndex = 25;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnProses
            // 
            btnProses.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProses.Location = new Point(360, 450);
            btnProses.Name = "btnProses";
            btnProses.Size = new Size(140, 42);
            btnProses.TabIndex = 26;
            btnProses.Text = "PROSES";
            btnProses.UseVisualStyleBackColor = true;
            btnProses.Click += btnProses_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(540, 450);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(140, 42);
            btnExit.TabIndex = 27;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // KasirForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 584);
            Controls.Add(btnExit);
            Controls.Add(btnProses);
            Controls.Add(btnClear);
            Controls.Add(txtKembali);
            Controls.Add(lblKembali);
            Controls.Add(txtBayar);
            Controls.Add(lblBayar);
            Controls.Add(txtTotal);
            Controls.Add(lblTotal);
            Controls.Add(txtSubMinuman);
            Controls.Add(lblSubMinuman);
            Controls.Add(numMinuman);
            Controls.Add(lblJumlahMinuman);
            Controls.Add(txtHargaMinuman);
            Controls.Add(lblHargaMinuman);
            Controls.Add(comboMinuman);
            Controls.Add(lblMinuman);
            Controls.Add(txtSubMakanan);
            Controls.Add(lblSubMakanan);
            Controls.Add(numMakanan);
            Controls.Add(lblJumlahMakanan);
            Controls.Add(txtHargaMakanan);
            Controls.Add(lblHargaMakanan);
            Controls.Add(comboMakanan);
            Controls.Add(lblMakanan);
            Controls.Add(txtKasir);
            Controls.Add(lblKasir);
            Controls.Add(lblTitle);
            Name = "KasirForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Aplikasi Kasir";
            ((System.ComponentModel.ISupportInitialize)numMakanan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinuman).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblKasir;
        private TextBox txtKasir;
        private Label lblMakanan;
        private ComboBox comboMakanan;
        private Label lblHargaMakanan;
        private TextBox txtHargaMakanan;
        private Label lblJumlahMakanan;
        private NumericUpDown numMakanan;
        private Label lblSubMakanan;
        private TextBox txtSubMakanan;
        private Label lblMinuman;
        private ComboBox comboMinuman;
        private Label lblHargaMinuman;
        private TextBox txtHargaMinuman;
        private Label lblJumlahMinuman;
        private NumericUpDown numMinuman;
        private Label lblSubMinuman;
        private TextBox txtSubMinuman;
        private Label lblTotal;
        private TextBox txtTotal;
        private Label lblBayar;
        private TextBox txtBayar;
        private Label lblKembali;
        private TextBox txtKembali;
        private Button btnClear;
        private Button btnProses;
        private Button btnExit;
    }
}
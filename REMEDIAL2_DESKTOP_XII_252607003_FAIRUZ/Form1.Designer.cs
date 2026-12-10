namespace REMEDIAL2_DESKTOP_XII_252607003_FAIRUZ
{
    partial class Form1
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
            this.txtKodeOrder = new System.Windows.Forms.TextBox();
            this.txtNamaPelanggan = new System.Windows.Forms.TextBox();
            this.txtJenisLayanan = new System.Windows.Forms.TextBox();
            this.txtTotalBiaya = new System.Windows.Forms.TextBox();
            this.txtBerat = new System.Windows.Forms.TextBox();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnBersihkan = new System.Windows.Forms.Button();
            this.btnCari = new System.Windows.Forms.Button();
            this.dgvLaundry = new System.Windows.Forms.DataGridView();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalOrder = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalPendapatan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaundry)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtKodeOrder
            // 
            this.txtKodeOrder.Location = new System.Drawing.Point(79, 51);
            this.txtKodeOrder.Name = "txtKodeOrder";
            this.txtKodeOrder.Size = new System.Drawing.Size(174, 20);
            this.txtKodeOrder.TabIndex = 0;
            // 
            // txtNamaPelanggan
            // 
            this.txtNamaPelanggan.Location = new System.Drawing.Point(79, 93);
            this.txtNamaPelanggan.Name = "txtNamaPelanggan";
            this.txtNamaPelanggan.Size = new System.Drawing.Size(174, 20);
            this.txtNamaPelanggan.TabIndex = 1;
            // 
            // txtJenisLayanan
            // 
            this.txtJenisLayanan.Location = new System.Drawing.Point(79, 129);
            this.txtJenisLayanan.Name = "txtJenisLayanan";
            this.txtJenisLayanan.Size = new System.Drawing.Size(174, 20);
            this.txtJenisLayanan.TabIndex = 2;
            // 
            // txtTotalBiaya
            // 
            this.txtTotalBiaya.Location = new System.Drawing.Point(79, 201);
            this.txtTotalBiaya.Name = "txtTotalBiaya";
            this.txtTotalBiaya.Size = new System.Drawing.Size(174, 20);
            this.txtTotalBiaya.TabIndex = 3;
            // 
            // txtBerat
            // 
            this.txtBerat.Location = new System.Drawing.Point(79, 166);
            this.txtBerat.Name = "txtBerat";
            this.txtBerat.Size = new System.Drawing.Size(174, 20);
            this.txtBerat.TabIndex = 3;
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(326, 12);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(181, 20);
            this.txtCari.TabIndex = 4;
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(398, 273);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(63, 26);
            this.btnSimpan.TabIndex = 5;
            this.btnSimpan.Text = "Tambah";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(466, 273);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(63, 26);
            this.btnHapus.TabIndex = 6;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnBersihkan
            // 
            this.btnBersihkan.Location = new System.Drawing.Point(534, 273);
            this.btnBersihkan.Name = "btnBersihkan";
            this.btnBersihkan.Size = new System.Drawing.Size(63, 26);
            this.btnBersihkan.TabIndex = 7;
            this.btnBersihkan.Text = "Clear";
            this.btnBersihkan.UseVisualStyleBackColor = true;
            this.btnBersihkan.Click += new System.EventHandler(this.btnBersihkan_Click);
            // 
            // btnCari
            // 
            this.btnCari.Location = new System.Drawing.Point(529, 10);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(62, 22);
            this.btnCari.TabIndex = 8;
            this.btnCari.Text = "Cari";
            this.btnCari.UseVisualStyleBackColor = true;
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
            // 
            // dgvLaundry
            // 
            this.dgvLaundry.AllowUserToAddRows = false;
            this.dgvLaundry.AllowUserToDeleteRows = false;
            this.dgvLaundry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaundry.Location = new System.Drawing.Point(279, 47);
            this.dgvLaundry.Name = "dgvLaundry";
            this.dgvLaundry.ReadOnly = true;
            this.dgvLaundry.Size = new System.Drawing.Size(490, 220);
            this.dgvLaundry.TabIndex = 9;
            this.dgvLaundry.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLaundry_CellContentClick);
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(87, 234);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(102, 21);
            this.cmbStatus.TabIndex = 12;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTotalOrder);
            this.panel1.Location = new System.Drawing.Point(12, 273);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(134, 89);
            this.panel1.TabIndex = 13;
            // 
            // lblTotalOrder
            // 
            this.lblTotalOrder.AutoSize = true;
            this.lblTotalOrder.Location = new System.Drawing.Point(3, 0);
            this.lblTotalOrder.Name = "lblTotalOrder";
            this.lblTotalOrder.Size = new System.Drawing.Size(35, 13);
            this.lblTotalOrder.TabIndex = 11;
            this.lblTotalOrder.Text = "label1";
            this.lblTotalOrder.Click += new System.EventHandler(this.lblTotalOrder_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblTotalPendapatan);
            this.panel2.Location = new System.Drawing.Point(177, 273);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(134, 89);
            this.panel2.TabIndex = 14;
            // 
            // lblTotalPendapatan
            // 
            this.lblTotalPendapatan.AutoSize = true;
            this.lblTotalPendapatan.Location = new System.Drawing.Point(3, 0);
            this.lblTotalPendapatan.Name = "lblTotalPendapatan";
            this.lblTotalPendapatan.Size = new System.Drawing.Size(35, 13);
            this.lblTotalPendapatan.TabIndex = 12;
            this.lblTotalPendapatan.Text = "label2";
            this.lblTotalPendapatan.Click += new System.EventHandler(this.lblTotalPendapatan_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dgvLaundry);
            this.Controls.Add(this.btnCari);
            this.Controls.Add(this.btnBersihkan);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.txtBerat);
            this.Controls.Add(this.txtTotalBiaya);
            this.Controls.Add(this.txtJenisLayanan);
            this.Controls.Add(this.txtNamaPelanggan);
            this.Controls.Add(this.txtKodeOrder);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaundry)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKodeOrder;
        private System.Windows.Forms.TextBox txtNamaPelanggan;
        private System.Windows.Forms.TextBox txtJenisLayanan;
        private System.Windows.Forms.TextBox txtTotalBiaya;
        private System.Windows.Forms.TextBox txtBerat;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnBersihkan;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.DataGridView dgvLaundry;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotalOrder;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalPendapatan;
    }
}


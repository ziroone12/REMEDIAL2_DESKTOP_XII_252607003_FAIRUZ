using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace REMEDIAL2_DESKTOP_XII_252607003_FAIRUZ
{
    public partial class Form1 : Form
    {
        string koneksi = "server=localhost;port=3306;user=root;password=;database=db_laundry_remedial2;";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            if (string.IsNullOrEmpty(txtKodeOrder.Text)|| string.IsNullOrEmpty(txtNamaPelanggan.Text)||
                string.IsNullOrEmpty(txtJenisLayanan.Text)|| string.IsNullOrEmpty(txtBerat.Text)|| string.IsNullOrEmpty(txtTotalBiaya.Text)|| string.IsNullOrEmpty(cmbStatus.Text))
            try
            {
                con.Open();
                string query = "INSERT INTO tb_order_laundry(kode_order,nama_pelanggan,jenis_layanan,berat_kg,total_biaya,status_cucian) values (@kode_order,@nama_pelanggan,@jenis_layanan,@berat_kg,@total_biaya,@status_cucian)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@total_biaya", txtTotalBiaya.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                tampilkanData();

                    txtKodeOrder.Clear();
                    txtNamaPelanggan.Clear();
                    txtJenisLayanan.Clear();
                    txtBerat.Clear();
                    txtTotalBiaya.Clear();


                }
            catch (Exception ex) {
                MessageBox.Show("Data gagal ditambahkan");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tampilkanData();
        }
        public void tampilkanData()
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            
            try
            {
                string query = "select * from tb_order_laundry";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                dgvLaundry.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("data gagal ditampilakn");
            }
        }

        private void dgvLaundry_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLaundry.Rows[e.RowIndex];
                txtKodeOrder.Text = row.Cells["id_order"].Value.ToString();
                txtNamaPelanggan.Text = row.Cells["nama_pelanggan"].Value.ToString();
                txtJenisLayanan.Text = row.Cells["jenis_layanan"].Value.ToString();
                txtBerat.Text = row.Cells["berat_kg"].Value.ToString();
                txtTotalBiaya.Text = row.Cells["total_biaya"].Value.ToString();
                cmbStatus.Text = row.Cells["status_cucian"].Value.ToString();
                tampilkanData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            try
            {
                con.Open();
                string query = "DELETE FROM tb_order_laundry WHERE kode_order = @kode_order";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@total_biaya", txtTotalBiaya.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                tampilkanData();

                txtKodeOrder.Clear();
                txtNamaPelanggan.Clear();
                txtJenisLayanan.Clear();
                txtBerat.Clear();
                txtTotalBiaya.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data gagal di hapus");
            }
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            try
            {
                con.Open();
                string query = "DELETE FROM tb_order_laundry";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@total_biaya", txtTotalBiaya.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                tampilkanData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data gagal di hapus");
            }
        }

        private void lblTotalOrder_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            con.Open();
            string query = "SELECT COUNT(id_order) as total_order FROM tb_order_laundry";
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
           

        }

        private void lblTotalPendapatan_Click(object sender, EventArgs e)
        {

        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCari_Click(object sender, EventArgs e)
        {

            MySqlConnection con = new MySqlConnection(koneksi);
            string query = "SELECT COUNT(id_order) as total_order FROM tb_order_laundry";
            MySqlCommand cmd = new MySqlCommand(query, con);
            
            DataTable dt = new DataTable();
           
        }
    }
}

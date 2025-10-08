using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace yazlab
{
    public partial class TarifGuncelleme : Form
    {
        private string connectionString = @"Server=DESKTOP-7I13OPT\SQLEXPRESS;Database=yazlab;Integrated Security=True;";

        public TarifGuncelleme()
        {
            InitializeComponent();
        }

        private void TarifGuncelleme_Load(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT TarifID, TarifAdi, Kategori, HazirlamaSuresi, Talimatlar FROM Tarifler";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                // DataGridView'e verileri yükle
                dataGridView1.DataSource = dataTable;

                // ID sütununu gizle (isteğe bağlı)
                dataGridView1.Columns["TarifID"].Visible = false;
            }
        }



        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int tarifID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["TarifID"].Value);
                string tarifAdi = textBoxTarifAdi.Text.Trim();
                string kategori = textBoxKategori.Text.Trim();
                int hazirlamaSuresi;
                int.TryParse(textBoxHazirlamaSuresi.Text.Trim(), out hazirlamaSuresi);
                string talimatlar = textBoxTalimatlar.Text.Trim();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Tarifler SET TarifAdi = @TarifAdi, Kategori = @Kategori, HazirlamaSuresi = @HazirlamaSuresi, Talimatlar = @Talimatlar WHERE TarifID = @TarifID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TarifID", tarifID);
                    command.Parameters.AddWithValue("@TarifAdi", tarifAdi);
                    command.Parameters.AddWithValue("@Kategori", kategori);
                    command.Parameters.AddWithValue("@HazirlamaSuresi", hazirlamaSuresi);
                    command.Parameters.AddWithValue("@Talimatlar", talimatlar);

                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Tarif başarıyla güncellendi.");
                // DataGridView'i tekrar doldur
                TarifGuncelleme_Load(sender, e);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Eğer geçerli bir satır seçildiyse
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Seçilen tarifin bilgilerini formdaki alanlara yükle
                textBoxTarifAdi.Text = row.Cells["TarifAdi"].Value.ToString();
                textBoxKategori.Text = row.Cells["Kategori"].Value.ToString();
                textBoxHazirlamaSuresi.Text = row.Cells["HazirlamaSuresi"].Value.ToString();
                textBoxTalimatlar.Text = row.Cells["Talimatlar"].Value.ToString();
            }
        }

        private void textBoxHazirlamaSuresi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuş girişini iptal et
            }
        }
    }
}

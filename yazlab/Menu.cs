using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace yazlab
{
    public partial class Menu : Form
    {
        private string connectionString = @"Server=DESKTOP-7I13OPT\SQLEXPRESS;Database=yazlab;Integrated Security=True;";

        public Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TarifEkle tarifEkle = new TarifEkle();
            tarifEkle.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TarifGuncelleme guncelle = new TarifGuncelleme();
            guncelle.Show();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            LoadTarifler(); // Form yüklendiğinde tarifleri yükle
        }

        private void LoadTarifler()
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

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null) // Eğer bir satır seçildiyse
            {
                // Seçilen tarifin ID'sini al
                int tarifID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["TarifID"].Value);

                // Kullanıcıya emin olup olmadığını sor
                DialogResult result = MessageBox.Show("Bu tarifi silmek istediğinizden emin misiniz?", "Onayla", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Tarif silme sorgusu
                        string query = "DELETE FROM Tarifler WHERE TarifID = @TarifID";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@TarifID", tarifID);

                        // Silme işlemi
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Tarif başarıyla silindi.");
                            // DataGridView'i güncelle, silinen kaydı gösterme
                            LoadTarifler(); // Silme işleminden sonra tarifleri yeniden yükle
                        }
                        else
                        {
                            MessageBox.Show("Silme işlemi başarısız oldu.");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz bir tarifi seçin.");
            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace yazlab
{
    public partial class TarifEkle : Form
    {
        private string connectionString = @"Server=DESKTOP-7I13OPT\SQLEXPRESS;Database=yazlab;Integrated Security=True;";

        public TarifEkle()
        {
            InitializeComponent();
        }

        private void TarifEkle_Load(object sender, EventArgs e)
        {
            LoadMalzemeler();
        }

        private void LoadMalzemeler()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT MalzemeID, MalzemeAdi FROM Malzemeler";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                comboBoxMalzeme.DataSource = dataTable;
                comboBoxMalzeme.DisplayMember = "MalzemeAdi";
                comboBoxMalzeme.ValueMember = "MalzemeID";
            }
        }





        private void ClearFields()
        {
            textBoxTarifAdi.Clear();
            textBoxKategori.Clear();
            textBoxHazirlamaSuresi.Clear();
            textBoxTalimatlar.Clear();
            textBoxMiktar.Clear();
        }

        private void buttonYeniMalzemeEkle_Click(object sender, EventArgs e)
        {
            string malzemeAdi = textBoxYeniMalzeme.Text.Trim();
            decimal birimFiyat;

            // Birim fiyatı kontrol et
            if (!decimal.TryParse(textBoxBirimFiyat.Text, out birimFiyat))
            {
                MessageBox.Show("Birim fiyatı geçerli bir sayı olmalıdır.");
                return;
            }

            // Toplam miktarı kontrol et
            if (!decimal.TryParse(textBoxToplamMiktar.Text, out decimal toplamMiktar))
            {
                MessageBox.Show("Toplam miktar geçerli bir sayı olmalıdır.");
                return;
            }

            string malzemeBirim = textBoxBirim.Text.Trim();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Mevcut malzeme kontrolü
                    string checkQuery = "SELECT COUNT(*) FROM Malzemeler WHERE MalzemeAdi = @MalzemeAdi";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@MalzemeAdi", malzemeAdi);

                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Bu malzeme zaten mevcut.");
                        return; // Aynı isimde malzeme varsa ekleme işlemini durdur
                    }

                    // Malzeme ekleme sorgusu
                    string query = "INSERT INTO Malzemeler (MalzemeAdi, BirimFiyat, ToplamMiktar, MalzemeBirim) VALUES (@MalzemeAdi, @BirimFiyat, @ToplamMiktar, @MalzemeBirim)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MalzemeAdi", malzemeAdi);
                    command.Parameters.AddWithValue("@BirimFiyat", birimFiyat);
                    command.Parameters.AddWithValue("@ToplamMiktar", toplamMiktar);
                    command.Parameters.AddWithValue("@MalzemeBirim", malzemeBirim);
                    command.ExecuteNonQuery();
                    MessageBox.Show("Yeni malzeme eklendi.");
                    LoadMalzemeler(); // Yeni malzemeyi yükle
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void buttonTarifEkle_Click(object sender, EventArgs e)
        {
            string tarifAdi = textBoxTarifAdi.Text.Trim();
            string kategori = textBoxKategori.Text.Trim();
            if (int.TryParse(textBoxHazirlamaSuresi.Text.Trim(), out int hazirlamaSuresi) && !string.IsNullOrWhiteSpace(tarifAdi) && !string.IsNullOrWhiteSpace(kategori))
            {
                string talimatlar = textBoxTalimatlar.Text.Trim();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Duplicate kontrolü için sorgu
                    string duplicateQuery = "SELECT COUNT(*) FROM Tarifler WHERE TarifAdi = @TarifAdi";
                    SqlCommand duplicateCommand = new SqlCommand(duplicateQuery, connection);
                    duplicateCommand.Parameters.AddWithValue("@TarifAdi", tarifAdi);

                    int count = Convert.ToInt32(duplicateCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Bu tarif zaten mevcut. Lütfen farklı bir tarif adı girin.");
                        return; // Aynı isimde tarif varsa ekleme işlemini durdur
                    }

                    // Tarif ekleme sorgusu
                    string query = "INSERT INTO Tarifler (TarifAdi, Kategori, HazirlamaSuresi, Talimatlar) VALUES (@TarifAdi, @Kategori, @HazirlamaSuresi, @Talimatlar); SELECT SCOPE_IDENTITY();";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TarifAdi", tarifAdi);
                    command.Parameters.AddWithValue("@Kategori", kategori);
                    command.Parameters.AddWithValue("@HazirlamaSuresi", hazirlamaSuresi);
                    command.Parameters.AddWithValue("@Talimatlar", talimatlar);

                    // Yeni tarifin ID'sini al
                    int tarifID = Convert.ToInt32(command.ExecuteScalar());

                    // Malzeme seçilmişse ve miktar girilmişse ekle
                    if (comboBoxMalzeme.SelectedValue != null && float.TryParse(textBoxMiktar.Text.Trim(), out float miktar))
                    {
                        int malzemeID = (int)comboBoxMalzeme.SelectedValue;

                        string malzemeQuery = "INSERT INTO TarifMalzeme (TarifID, MalzemeID, MalzemeMiktar) VALUES (@TarifID, @MalzemeID, @MalzemeMiktar)";
                        SqlCommand malzemeCommand = new SqlCommand(malzemeQuery, connection);
                        malzemeCommand.Parameters.AddWithValue("@TarifID", tarifID);
                        malzemeCommand.Parameters.AddWithValue("@MalzemeID", malzemeID);
                        malzemeCommand.Parameters.AddWithValue("@MalzemeMiktar", miktar);
                        malzemeCommand.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Tarif eklendi!");
                ClearFields(); // Alanları temizle
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurduğunuzdan emin olun.");
            }
        }

        private void textBoxHazirlamaSuresi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuş girişini iptal et
            }
        }

        private void textBoxMiktar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuş girişini iptal et
            }
        }

        private void textBoxToplamMiktar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuş girişini iptal et
            }
        }

        private void textBoxBirimFiyat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuş girişini iptal et
            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace yazlab
{
    public partial class AnaEkran : Form
    {
        private string connectionString = @"Server=DESKTOP-7I13OPT\SQLEXPRESS;Database=yazlab;Integrated Security=True;";

        public AnaEkran()
        {
            InitializeComponent();
        }

        private void AnaEkran_Load(object sender, EventArgs e)
        {
            comboBoxSortBy.Items.Add("Hazýrlama Süresi");
            comboBoxSortBy.Items.Add("Maliyet");

            // Sýralama yönleri için ComboBox'a öðeler ekle
            comboBoxSortOrder.Items.Add("Artan");
            comboBoxSortOrder.Items.Add("Azalan");

            // ComboBox'ta varsayýlan olarak ilk öðeleri seçili yap
            comboBoxSortBy.SelectedIndex = 0;
            comboBoxSortOrder.SelectedIndex = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Tarifler, eksik malzeme ve toplam malzeme bilgilerini içeren SQL sorgusu
                    string query = @"
SELECT t.TarifAdi, t.Kategori, t.HazirlamaSuresi, 
       COUNT(CASE WHEN tm.MalzemeMiktar > m.ToplamMiktar THEN 1 END) AS EksikMalzemeSayisi,
       COUNT(tm.MalzemeID) AS ToplamMalzemeSayisi
FROM Tarifler t
INNER JOIN TarifMalzeme tm ON t.TarifID = tm.TarifID
INNER JOIN Malzemeler m ON tm.MalzemeID = m.MalzemeID
GROUP BY t.TarifAdi, t.Kategori, t.HazirlamaSuresi";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // DataGridView sütunlarýný sýfýrla
                    dataGridView1.Columns.Clear();

                    // Sütun baþlýklarýný ve sýralamalarýný ayarla
                    dataGridView1.DataSource = dataTable;
                    dataGridView1.Columns[0].HeaderText = "Tarif Ýsimleri";
                    dataGridView1.Columns[1].HeaderText = "Kategori";
                    dataGridView1.Columns[2].HeaderText = "Hazýrlanma Süresi (dk)";
                    dataGridView1.Columns[3].HeaderText = "Eksik Malzeme Sayýsý";
                    dataGridView1.Columns[4].HeaderText = "Toplam Malzeme Sayýsý"; // Yeni sütun

                    // Sütun geniþliklerini ayarla
                    dataGridView1.Columns[0].Width = 150; // Tarif Ýsimleri
                    dataGridView1.Columns[1].Width = 100; // Kategori
                    dataGridView1.Columns[2].Width = 150; // Hazýrlanma Süresi
                    dataGridView1.Columns[3].Width = 150; // Eksik Malzeme Sayýsý
                    dataGridView1.Columns[4].Width = 150; // Toplam Malzeme Sayýsý

                    // Malzemeleri ve kategorileri yükle
                    LoadMalzemeler();
                    LoadKategoriler();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }

            // Satýr renklendirme iþlemi için RowPrePaint olayýna abone ol
            dataGridView1.RowPrePaint += new DataGridViewRowPrePaintEventHandler(dataGridView1_RowPrePaint);
        }



        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            // Kontrol edin: "EksikMalzemeSayisi" sütunu gerçekten var mý?
            if (dataGridView1.Columns.Contains("EksikMalzemeSayisi"))
            {
                var cellValue = dataGridView1.Rows[e.RowIndex].Cells["EksikMalzemeSayisi"].Value;

                // Eðer hücre deðeri null ise, bu durumda hata alýrsýnýz
                if (cellValue != null)
                {
                    int eksikMalzemeSayisi = (int)cellValue;

                    if (eksikMalzemeSayisi > 0)
                    {
                        // Arka plan rengini deðiþtir
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    }
                    else
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Green;
                    }
                }
            }
        }


        private void LoadMalzemeler()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Malzemeler tablosundan tüm malzemeleri çek
                    string query = "SELECT MalzemeAdi FROM Malzemeler"; // Kendi tablonuzun adýný ve sütunlarýný kontrol edin
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    // Malzemeleri CheckedListBox'a ekle
                    while (reader.Read())
                    {
                        checkedListBoxMalzemeler.Items.Add(reader["MalzemeAdi"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Malzemeler yüklenirken hata: " + ex.Message);
                }
            }
        }



        private void SearchByTarifAdi(string tarifAdi)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT TarifAdi, Kategori, HazirlamaSuresi FROM Tarifler WHERE TarifAdi LIKE @TarifAdi";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TarifAdi", "%" + tarifAdi + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void SearchByMalzeme(List<string> selectedMalzemeler)
        {
            if (selectedMalzemeler.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir malzeme seçiniz.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Seçilen malzemeleri SQL sorgusuna uygun hale getirin
                    string malzemelerQueryPart = string.Join("','", selectedMalzemeler);
                    string query = $@"
                SELECT t.TarifAdi, 
                       COUNT(tm.MalzemeID) AS MatchingMalzemeCount, 
                       (COUNT(tm.MalzemeID) * 100.0 / @SelectedMalzemeCount) AS EslesmeYuzdesi
                FROM Tarifler t
                INNER JOIN TarifMalzeme tm ON t.TarifID = tm.TarifID
                INNER JOIN Malzemeler m ON tm.MalzemeID = m.MalzemeID
                WHERE m.MalzemeAdi IN ('{malzemelerQueryPart}')
                GROUP BY t.TarifAdi
                ORDER BY EslesmeYuzdesi DESC";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@SelectedMalzemeCount", selectedMalzemeler.Count);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Sonuçlarý listele
                    dataGridView1.DataSource = dataTable;

                    // Kolon baþlýklarýný ayarla
                    dataGridView1.Columns[0].HeaderText = "Tarif Adý";
                    dataGridView1.Columns[1].HeaderText = "Eþleþen Malzeme Sayýsý";
                    dataGridView1.Columns[2].HeaderText = "Eþleþme Yüzdesi (%)";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void LoadTarifler()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Sorgunun baþlangýç kýsmý
                    string query = @"
            SELECT t.TarifAdi, t.Kategori, t.HazirlamaSuresi, 
                   SUM(tm.MalzemeMiktar * m.BirimFiyat) AS ToplamMaliyet,
                   COUNT(tm.MalzemeID) AS MalzemeSayisi
            FROM Tarifler t
            INNER JOIN TarifMalzeme tm ON t.TarifID = tm.TarifID
            INNER JOIN Malzemeler m ON tm.MalzemeID = m.MalzemeID
            WHERE 1=1";

                    // Filtreler için deðiþkenler ve sorgu eklemeleri
                    if (!string.IsNullOrEmpty(comboBoxKategori.Text))
                    {
                        query += " AND t.Kategori = @Kategori";
                    }

                    // Malzeme sayýsý için þartý WHERE yerine HAVING ifadesine ekle
                    if (!string.IsNullOrEmpty(textBox1.Text) && int.TryParse(textBox1.Text, out int malzemeSayisi) && malzemeSayisi > 0)
                    {
                        // HAVING ifadesi burada kullanýlacak
                        query += " GROUP BY t.TarifAdi, t.Kategori, t.HazirlamaSuresi HAVING COUNT(tm.MalzemeID) >= @MalzemeSayisi";
                    }
                    else
                    {
                        // GROUP BY ifadesini buraya ekleyin
                        query += " GROUP BY t.TarifAdi, t.Kategori, t.HazirlamaSuresi";
                    }

                    // Maliyet aralýðýna göre filtreleme
                    if (!string.IsNullOrEmpty(textBoxMinMaliyet.Text) && !string.IsNullOrEmpty(textBoxMaxMaliyet.Text))
                    {
                        query += " HAVING SUM(tm.MalzemeMiktar * m.BirimFiyat) BETWEEN @MinMaliyet AND @MaxMaliyet";
                    }

                    // Sýralama Kriteri
                    string sortBy = comboBoxSortBy.Text == "Hazýrlama Süresi" ? "t.HazirlamaSuresi" : "ToplamMaliyet";
                    string sortOrder = comboBoxSortOrder.Text == "Artan" ? "ASC" : "DESC";
                    query += $" ORDER BY {sortBy} {sortOrder}";

                    SqlCommand command = new SqlCommand(query, connection);

                    // Parametreler
                    if (!string.IsNullOrEmpty(comboBoxKategori.Text))
                    {
                        command.Parameters.AddWithValue("@Kategori", comboBoxKategori.Text);
                    }

                    if (!string.IsNullOrEmpty(textBox1.Text) && int.TryParse(textBox1.Text, out malzemeSayisi) && malzemeSayisi > 0)
                    {
                        command.Parameters.AddWithValue("@MalzemeSayisi", malzemeSayisi);
                    }

                    if (!string.IsNullOrEmpty(textBoxMinMaliyet.Text) && !string.IsNullOrEmpty(textBoxMaxMaliyet.Text))
                    {
                        command.Parameters.AddWithValue("@MinMaliyet", decimal.Parse(textBoxMinMaliyet.Text));
                        command.Parameters.AddWithValue("@MaxMaliyet", decimal.Parse(textBoxMaxMaliyet.Text));
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;

                    // DataGridView kolon baþlýklarýný ayarla
                    dataGridView1.Columns[0].HeaderText = "Tarif Ýsimleri";
                    dataGridView1.Columns[1].HeaderText = "Kategori";
                    dataGridView1.Columns[2].HeaderText = "Hazýrlanma Süresi (dk)";
                    dataGridView1.Columns[3].HeaderText = "Toplam Maliyet (TL)";
                    dataGridView1.Columns[4].HeaderText = "Malzeme Sayýsý";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex >= 0) // Geçerli bir satýr seçildiyse
                {
                    // Seçilen satýrýn 'TarifAdi' deðerini al
                    string selectedTarifAdi = dataGridView1.Rows[e.RowIndex].Cells["TarifAdi"].Value.ToString();

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        try
                        {
                            connection.Open();

                            // SQL sorgusu: seçilen tarifin 'Talimatlar' sütununu al
                            string query = "SELECT Talimatlar FROM Tarifler WHERE TarifAdi = @TarifAdi";
                            SqlCommand command = new SqlCommand(query, connection);
                            command.Parameters.AddWithValue("@TarifAdi", selectedTarifAdi);

                            // Veritabanýndan sonucu çek
                            SqlDataReader reader = command.ExecuteReader();
                            if (reader.Read())
                            {
                                // 'Talimatlar' sütunundaki deðeri RichTextBox'a yazdýr
                                richTextBox1.Text = reader["Talimatlar"].ToString();
                            }

                            reader.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Hata: " + ex.Message);
                        }
                    }
                }
            }
        }
        private void SortTarifler()
        {
            string sortBy = comboBoxSortBy.SelectedItem.ToString();
            string sortOrder = comboBoxSortOrder.SelectedItem.ToString();

            // Sýralama kriterine göre SQL'de kullanýlacak sütunu belirle
            string orderByColumn;
            if (sortBy == "Hazýrlama Süresi")
            {
                orderByColumn = "HazirlamaSuresi";
            }
            else if (sortBy == "Maliyet")
            {
                orderByColumn = "ToplamMaliyet";
            }
            else
            {
                orderByColumn = "HazirlamaSuresi"; // Varsayýlan olarak hazýrlama süresine göre sýralansýn
            }

            // Sýralama yönünü belirle (ASC veya DESC)
            string orderDirection = (sortOrder == "Artan") ? "ASC" : "DESC";

            // SQL sorgusunu sýralama koþullarý ile birleþtir
            string query = $@"
        SELECT t.TarifAdi, t.Kategori, t.HazirlamaSuresi, 
               SUM(tm.MalzemeMiktar * m.BirimFiyat) AS ToplamMaliyet
        FROM Tarifler t
        INNER JOIN TarifMalzeme tm ON t.TarifID = tm.TarifID
        INNER JOIN Malzemeler m ON tm.MalzemeID = m.MalzemeID
        GROUP BY t.TarifAdi, t.Kategori, t.HazirlamaSuresi
        ORDER BY {orderByColumn} {orderDirection}";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;

                    // DataGridView kolon baþlýklarýný ayarla
                    dataGridView1.Columns[0].HeaderText = "Tarif Ýsimleri";
                    dataGridView1.Columns[1].HeaderText = "Kategori";
                    dataGridView1.Columns[2].HeaderText = "Hazýrlanma Süresi (dk)";
                    dataGridView1.Columns[3].HeaderText = "Toplam Maliyet (TL)";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
        private void LoadKategoriler()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT DISTINCT Kategori FROM Tarifler";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBoxKategori.Items.Add(reader["Kategori"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kategoriler yüklenirken hata: " + ex.Message);
                }
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxTarifAdi.Text))
            {
                // Tarif adýna göre arama yap
                SearchByTarifAdi(textBoxTarifAdi.Text);
            }
            else if (checkedListBoxMalzemeler.CheckedItems.Count > 0) // Birden fazla malzeme seçilebilir
            {
                // Seçilen malzemeleri al
                List<string> selectedMalzemeler = checkedListBoxMalzemeler.CheckedItems.Cast<string>().ToList();
                SearchByMalzeme(selectedMalzemeler);
            }
            else
            {
                MessageBox.Show("Lütfen bir malzeme seçin.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SortTarifler();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadTarifler();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuþ giriþini iptal et
            }
        }

        private void textBoxMinMaliyet_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuþ giriþini iptal et
            }
        }

        private void textBoxMaxMaliyet_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Tuþ giriþini iptal et
            }
        }
        
    }
}

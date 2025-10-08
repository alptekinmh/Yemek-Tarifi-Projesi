namespace yazlab
{
    partial class TarifGuncelleme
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
            dataGridView1 = new DataGridView();
            buttonGuncelle = new Button();
            textBoxTarifAdi = new TextBox();
            textBoxKategori = new TextBox();
            textBoxHazirlamaSuresi = new TextBox();
            textBoxTalimatlar = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(299, 33);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(456, 299);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // buttonGuncelle
            // 
            buttonGuncelle.Location = new Point(142, 309);
            buttonGuncelle.Name = "buttonGuncelle";
            buttonGuncelle.Size = new Size(75, 23);
            buttonGuncelle.TabIndex = 1;
            buttonGuncelle.Text = "Güncelle";
            buttonGuncelle.UseVisualStyleBackColor = true;
            buttonGuncelle.Click += buttonGuncelle_Click;
            // 
            // textBoxTarifAdi
            // 
            textBoxTarifAdi.Location = new Point(133, 50);
            textBoxTarifAdi.Name = "textBoxTarifAdi";
            textBoxTarifAdi.Size = new Size(100, 23);
            textBoxTarifAdi.TabIndex = 2;
            // 
            // textBoxKategori
            // 
            textBoxKategori.Location = new Point(133, 112);
            textBoxKategori.Name = "textBoxKategori";
            textBoxKategori.Size = new Size(100, 23);
            textBoxKategori.TabIndex = 3;
            // 
            // textBoxHazirlamaSuresi
            // 
            textBoxHazirlamaSuresi.Location = new Point(133, 172);
            textBoxHazirlamaSuresi.Name = "textBoxHazirlamaSuresi";
            textBoxHazirlamaSuresi.Size = new Size(100, 23);
            textBoxHazirlamaSuresi.TabIndex = 4;
            textBoxHazirlamaSuresi.KeyPress += textBoxHazirlamaSuresi_KeyPress;
            // 
            // textBoxTalimatlar
            // 
            textBoxTalimatlar.Location = new Point(133, 233);
            textBoxTalimatlar.Name = "textBoxTalimatlar";
            textBoxTalimatlar.Size = new Size(100, 23);
            textBoxTalimatlar.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 53);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 6;
            label1.Text = "Tarif Adi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 120);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 7;
            label2.Text = "Kategori:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 175);
            label3.Name = "label3";
            label3.Size = new Size(104, 15);
            label3.TabIndex = 8;
            label3.Text = "Hazırlanma Süresi:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 241);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 9;
            label4.Text = "Talimatlar:";
            // 
            // TarifGuncelleme
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxTalimatlar);
            Controls.Add(textBoxHazirlamaSuresi);
            Controls.Add(textBoxKategori);
            Controls.Add(textBoxTarifAdi);
            Controls.Add(buttonGuncelle);
            Controls.Add(dataGridView1);
            Name = "TarifGuncelleme";
            Text = "TarifGuncelleme";
            Load += TarifGuncelleme_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button buttonGuncelle;
        private TextBox textBoxTarifAdi;
        private TextBox textBoxKategori;
        private TextBox textBoxHazirlamaSuresi;
        private TextBox textBoxTalimatlar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
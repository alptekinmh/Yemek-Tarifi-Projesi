namespace yazlab
{
    partial class TarifEkle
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
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBoxMiktar = new TextBox();
            textBoxTalimatlar = new TextBox();
            textBoxHazirlamaSuresi = new TextBox();
            textBoxKategori = new TextBox();
            textBoxTarifAdi = new TextBox();
            comboBoxMalzeme = new ComboBox();
            label6 = new Label();
            buttonYeniMalzemeEkle = new Button();
            buttonTarifEkle = new Button();
            textBoxYeniMalzeme = new TextBox();
            textBoxToplamMiktar = new TextBox();
            textBoxBirimFiyat = new TextBox();
            textBoxBirim = new TextBox();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(545, 34);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 22;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(417, 33);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(154, 33);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 19;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 34);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 18;
            // 
            // textBoxMiktar
            // 
            textBoxMiktar.Location = new Point(24, 203);
            textBoxMiktar.Name = "textBoxMiktar";
            textBoxMiktar.Size = new Size(100, 23);
            textBoxMiktar.TabIndex = 17;
            textBoxMiktar.Text = "(Miktar)";
            textBoxMiktar.KeyPress += textBoxMiktar_KeyPress;
            // 
            // textBoxTalimatlar
            // 
            textBoxTalimatlar.Location = new Point(24, 162);
            textBoxTalimatlar.Name = "textBoxTalimatlar";
            textBoxTalimatlar.Size = new Size(100, 23);
            textBoxTalimatlar.TabIndex = 16;
            textBoxTalimatlar.Text = "(Talimatlar)";
            // 
            // textBoxHazirlamaSuresi
            // 
            textBoxHazirlamaSuresi.Location = new Point(24, 116);
            textBoxHazirlamaSuresi.Name = "textBoxHazirlamaSuresi";
            textBoxHazirlamaSuresi.Size = new Size(100, 23);
            textBoxHazirlamaSuresi.TabIndex = 15;
            textBoxHazirlamaSuresi.Text = "(Hazırlama Süresi)";
            textBoxHazirlamaSuresi.KeyPress += textBoxHazirlamaSuresi_KeyPress;
            // 
            // textBoxKategori
            // 
            textBoxKategori.Location = new Point(24, 74);
            textBoxKategori.Name = "textBoxKategori";
            textBoxKategori.Size = new Size(100, 23);
            textBoxKategori.TabIndex = 14;
            textBoxKategori.Text = "(Kategori)";
            // 
            // textBoxTarifAdi
            // 
            textBoxTarifAdi.Location = new Point(24, 31);
            textBoxTarifAdi.Name = "textBoxTarifAdi";
            textBoxTarifAdi.Size = new Size(100, 23);
            textBoxTarifAdi.TabIndex = 13;
            textBoxTarifAdi.Text = "(Tarif Adı)";
            // 
            // comboBoxMalzeme
            // 
            comboBoxMalzeme.FormattingEnabled = true;
            comboBoxMalzeme.Location = new Point(14, 272);
            comboBoxMalzeme.Name = "comboBoxMalzeme";
            comboBoxMalzeme.Size = new Size(121, 23);
            comboBoxMalzeme.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 245);
            label6.Name = "label6";
            label6.Size = new Size(101, 15);
            label6.TabIndex = 24;
            label6.Text = "(Malzeme Seçimi)";
            // 
            // buttonYeniMalzemeEkle
            // 
            buttonYeniMalzemeEkle.Location = new Point(475, 203);
            buttonYeniMalzemeEkle.Name = "buttonYeniMalzemeEkle";
            buttonYeniMalzemeEkle.Size = new Size(123, 33);
            buttonYeniMalzemeEkle.TabIndex = 25;
            buttonYeniMalzemeEkle.Text = "Malzeme Ekle";
            buttonYeniMalzemeEkle.UseVisualStyleBackColor = true;
            buttonYeniMalzemeEkle.Click += buttonYeniMalzemeEkle_Click;
            // 
            // buttonTarifEkle
            // 
            buttonTarifEkle.Location = new Point(41, 318);
            buttonTarifEkle.Name = "buttonTarifEkle";
            buttonTarifEkle.Size = new Size(65, 40);
            buttonTarifEkle.TabIndex = 26;
            buttonTarifEkle.Text = "Tarif Ekle";
            buttonTarifEkle.UseVisualStyleBackColor = true;
            buttonTarifEkle.Click += buttonTarifEkle_Click;
            // 
            // textBoxYeniMalzeme
            // 
            textBoxYeniMalzeme.Location = new Point(475, 30);
            textBoxYeniMalzeme.Name = "textBoxYeniMalzeme";
            textBoxYeniMalzeme.Size = new Size(111, 23);
            textBoxYeniMalzeme.TabIndex = 27;
            textBoxYeniMalzeme.Text = "Yeni malzeme adı:";
            // 
            // textBoxToplamMiktar
            // 
            textBoxToplamMiktar.Location = new Point(475, 74);
            textBoxToplamMiktar.Name = "textBoxToplamMiktar";
            textBoxToplamMiktar.Size = new Size(164, 23);
            textBoxToplamMiktar.TabIndex = 28;
            textBoxToplamMiktar.Text = "Yeni malzeme toplam miktar";
            textBoxToplamMiktar.KeyPress += textBoxToplamMiktar_KeyPress;
            // 
            // textBoxBirimFiyat
            // 
            textBoxBirimFiyat.Location = new Point(475, 162);
            textBoxBirimFiyat.Name = "textBoxBirimFiyat";
            textBoxBirimFiyat.Size = new Size(164, 23);
            textBoxBirimFiyat.TabIndex = 29;
            textBoxBirimFiyat.Text = "Yeni malzeme birim fiyat";
            textBoxBirimFiyat.KeyPress += textBoxBirimFiyat_KeyPress;
            // 
            // textBoxBirim
            // 
            textBoxBirim.Location = new Point(475, 116);
            textBoxBirim.Name = "textBoxBirim";
            textBoxBirim.Size = new Size(164, 23);
            textBoxBirim.TabIndex = 30;
            textBoxBirim.Text = "Yeni malzeme birim";
            // 
            // TarifEkle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxBirim);
            Controls.Add(textBoxBirimFiyat);
            Controls.Add(textBoxToplamMiktar);
            Controls.Add(textBoxYeniMalzeme);
            Controls.Add(buttonTarifEkle);
            Controls.Add(buttonYeniMalzemeEkle);
            Controls.Add(label6);
            Controls.Add(comboBoxMalzeme);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxMiktar);
            Controls.Add(textBoxTalimatlar);
            Controls.Add(textBoxHazirlamaSuresi);
            Controls.Add(textBoxKategori);
            Controls.Add(textBoxTarifAdi);
            Name = "TarifEkle";
            Text = "TarifEkle";
            Load += TarifEkle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox textBoxMiktar;
        private TextBox textBoxTalimatlar;
        private TextBox textBoxHazirlamaSuresi;
        private TextBox textBoxKategori;
        private TextBox textBoxTarifAdi;
        private ComboBox comboBoxMalzeme;
        private Label label6;
        private Button buttonYeniMalzemeEkle;
        private Button buttonTarifEkle;
        private TextBox textBoxYeniMalzeme;
        private TextBox textBoxToplamMiktar;
        private TextBox textBoxBirimFiyat;
        private TextBox textBoxBirim;
    }
}
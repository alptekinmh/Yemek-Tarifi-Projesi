namespace yazlab
{
    partial class AnaEkran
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaEkran));
            button1 = new Button();
            dataGridView1 = new DataGridView();
            richTextBox1 = new RichTextBox();
            textBoxTarifAdi = new TextBox();
            button2 = new Button();
            checkedListBoxMalzemeler = new CheckedListBox();
            label1 = new Label();
            label2 = new Label();
            comboBoxSortBy = new ComboBox();
            comboBoxSortOrder = new ComboBox();
            button3 = new Button();
            label3 = new Label();
            comboBoxKategori = new ComboBox();
            textBoxMinMaliyet = new TextBox();
            textBoxMaxMaliyet = new TextBox();
            button4 = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBox1 = new TextBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Location = new Point(21, 44);
            button1.Name = "button1";
            button1.Size = new Size(87, 29);
            button1.TabIndex = 1;
            button1.Text = "MENÜ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(274, 152);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(451, 345);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(746, 152);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(259, 139);
            richTextBox1.TabIndex = 8;
            richTextBox1.Text = "";
            // 
            // textBoxTarifAdi
            // 
            textBoxTarifAdi.Location = new Point(21, 108);
            textBoxTarifAdi.Name = "textBoxTarifAdi";
            textBoxTarifAdi.Size = new Size(121, 23);
            textBoxTarifAdi.TabIndex = 9;
            // 
            // button2
            // 
            button2.Location = new Point(170, 184);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 11;
            button2.Text = "ARA";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // checkedListBoxMalzemeler
            // 
            checkedListBoxMalzemeler.FormattingEnabled = true;
            checkedListBoxMalzemeler.Location = new Point(21, 152);
            checkedListBoxMalzemeler.Name = "checkedListBoxMalzemeler";
            checkedListBoxMalzemeler.Size = new Size(121, 94);
            checkedListBoxMalzemeler.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Forte", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(274, 27);
            label1.Name = "label1";
            label1.Size = new Size(56, 17);
            label1.TabIndex = 13;
            label1.Text = "Sırala";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 90);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 14;
            label2.Text = "Arama";
            // 
            // comboBoxSortBy
            // 
            comboBoxSortBy.FormattingEnabled = true;
            comboBoxSortBy.Location = new Point(274, 64);
            comboBoxSortBy.Name = "comboBoxSortBy";
            comboBoxSortBy.Size = new Size(87, 23);
            comboBoxSortBy.TabIndex = 15;
            // 
            // comboBoxSortOrder
            // 
            comboBoxSortOrder.FormattingEnabled = true;
            comboBoxSortOrder.Location = new Point(274, 108);
            comboBoxSortOrder.Name = "comboBoxSortOrder";
            comboBoxSortOrder.Size = new Size(87, 23);
            comboBoxSortOrder.TabIndex = 16;
            // 
            // button3
            // 
            button3.Location = new Point(378, 64);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 17;
            button3.Text = "Sırala";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Forte", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(555, 27);
            label3.Name = "label3";
            label3.Size = new Size(67, 17);
            label3.TabIndex = 18;
            label3.Text = "Filtrele";
            // 
            // comboBoxKategori
            // 
            comboBoxKategori.FormattingEnabled = true;
            comboBoxKategori.Location = new Point(555, 64);
            comboBoxKategori.Name = "comboBoxKategori";
            comboBoxKategori.Size = new Size(96, 23);
            comboBoxKategori.TabIndex = 19;
            // 
            // textBoxMinMaliyet
            // 
            textBoxMinMaliyet.Location = new Point(693, 64);
            textBoxMinMaliyet.Name = "textBoxMinMaliyet";
            textBoxMinMaliyet.Size = new Size(100, 23);
            textBoxMinMaliyet.TabIndex = 21;
            textBoxMinMaliyet.KeyPress += textBoxMinMaliyet_KeyPress;
            // 
            // textBoxMaxMaliyet
            // 
            textBoxMaxMaliyet.Location = new Point(821, 65);
            textBoxMaxMaliyet.Name = "textBoxMaxMaliyet";
            textBoxMaxMaliyet.Size = new Size(100, 23);
            textBoxMaxMaliyet.TabIndex = 22;
            textBoxMaxMaliyet.KeyPress += textBoxMaxMaliyet_KeyPress;
            // 
            // button4
            // 
            button4.Location = new Point(693, 104);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 23;
            button4.Text = "Fitrele";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(498, 67);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 24;
            label4.Text = "Kategori";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(435, 108);
            label5.Name = "label5";
            label5.Size = new Size(114, 15);
            label5.TabIndex = 25;
            label5.Text = "Minimum malzeme:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(693, 44);
            label6.Name = "label6";
            label6.Size = new Size(70, 15);
            label6.TabIndex = 26;
            label6.Text = "Min Maliyet";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(821, 44);
            label7.Name = "label7";
            label7.Size = new Size(72, 15);
            label7.TabIndex = 27;
            label7.Text = "Max Maliyet";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(555, 104);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(96, 23);
            textBox1.TabIndex = 29;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(799, 63);
            label8.Name = "label8";
            label8.Size = new Size(16, 21);
            label8.TabIndex = 30;
            label8.Text = "-";
            // 
            // AnaEkran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1047, 518);
            Controls.Add(label8);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button4);
            Controls.Add(textBoxMaxMaliyet);
            Controls.Add(textBoxMinMaliyet);
            Controls.Add(comboBoxKategori);
            Controls.Add(label3);
            Controls.Add(button3);
            Controls.Add(comboBoxSortOrder);
            Controls.Add(comboBoxSortBy);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(checkedListBoxMalzemeler);
            Controls.Add(button2);
            Controls.Add(textBoxTarifAdi);
            Controls.Add(richTextBox1);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Name = "AnaEkran";
            Text = "Ana Ekran";
            Load += AnaEkran_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private DataGridView dataGridView1;
        private RichTextBox richTextBox1;
        private TextBox textBoxTarifAdi;
        private Button button2;
        private CheckedListBox checkedListBoxMalzemeler;
        private Label label1;
        private Label label2;
        private ComboBox comboBoxSortBy;
        private ComboBox comboBoxSortOrder;
        private Button button3;
        private Label label3;
        private ComboBox comboBoxKategori;
        private TextBox textBoxMinMaliyet;
        private TextBox textBoxMaxMaliyet;
        private Button button4;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBox1;
        private Label label8;
    }
}

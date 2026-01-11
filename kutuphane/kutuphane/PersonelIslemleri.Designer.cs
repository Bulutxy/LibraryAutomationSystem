namespace kutuphane
{
    partial class PersonelIslemleri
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
            this.sifreTekrarTextBox = new System.Windows.Forms.TextBox();
            this.sifreTextBox = new System.Windows.Forms.TextBox();
            this.kullaniciAdiTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.adSoytextBox = new System.Windows.Forms.TextBox();
            this.personelEkleButton = new System.Windows.Forms.Button();
            this.personelSilButton = new System.Windows.Forms.Button();
            this.uyeGosterButton = new System.Windows.Forms.Button();
            this.geriButton = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.personelGuncelleButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // sifreTekrarTextBox
            // 
            this.sifreTekrarTextBox.Location = new System.Drawing.Point(129, 319);
            this.sifreTekrarTextBox.Name = "sifreTekrarTextBox";
            this.sifreTekrarTextBox.Size = new System.Drawing.Size(100, 22);
            this.sifreTekrarTextBox.TabIndex = 53;
            // 
            // sifreTextBox
            // 
            this.sifreTextBox.Location = new System.Drawing.Point(129, 279);
            this.sifreTextBox.Name = "sifreTextBox";
            this.sifreTextBox.Size = new System.Drawing.Size(100, 22);
            this.sifreTextBox.TabIndex = 52;
            // 
            // kullaniciAdiTextBox
            // 
            this.kullaniciAdiTextBox.Location = new System.Drawing.Point(129, 239);
            this.kullaniciAdiTextBox.Name = "kullaniciAdiTextBox";
            this.kullaniciAdiTextBox.Size = new System.Drawing.Size(100, 22);
            this.kullaniciAdiTextBox.TabIndex = 51;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 325);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 50;
            this.label4.Text = "Şifre Tekrar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 285);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 49;
            this.label3.Text = "Şifre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 16);
            this.label2.TabIndex = 48;
            this.label2.Text = "Kullanıcı Adı :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 47;
            this.label1.Text = "Ad Soyad :";
            // 
            // adSoytextBox
            // 
            this.adSoytextBox.Location = new System.Drawing.Point(129, 199);
            this.adSoytextBox.Name = "adSoytextBox";
            this.adSoytextBox.Size = new System.Drawing.Size(100, 22);
            this.adSoytextBox.TabIndex = 46;
            // 
            // personelEkleButton
            // 
            this.personelEkleButton.Location = new System.Drawing.Point(24, 395);
            this.personelEkleButton.Name = "personelEkleButton";
            this.personelEkleButton.Size = new System.Drawing.Size(228, 44);
            this.personelEkleButton.TabIndex = 45;
            this.personelEkleButton.Text = "PERSONEL EKLE";
            this.personelEkleButton.UseVisualStyleBackColor = true;
            this.personelEkleButton.Click += new System.EventHandler(this.uyeEkleButton_Click);
            // 
            // personelSilButton
            // 
            this.personelSilButton.BackColor = System.Drawing.Color.Maroon;
            this.personelSilButton.Location = new System.Drawing.Point(572, 394);
            this.personelSilButton.Name = "personelSilButton";
            this.personelSilButton.Size = new System.Drawing.Size(228, 44);
            this.personelSilButton.TabIndex = 44;
            this.personelSilButton.Text = "PERSONEL SİL\r\n";
            this.personelSilButton.UseVisualStyleBackColor = false;
            this.personelSilButton.Click += new System.EventHandler(this.personelSilButton_Click);
            // 
            // uyeGosterButton
            // 
            this.uyeGosterButton.Location = new System.Drawing.Point(290, 199);
            this.uyeGosterButton.Name = "uyeGosterButton";
            this.uyeGosterButton.Size = new System.Drawing.Size(228, 44);
            this.uyeGosterButton.TabIndex = 43;
            this.uyeGosterButton.Text = "PERSONEL GÖRÜNTÜLE";
            this.uyeGosterButton.UseVisualStyleBackColor = true;
            this.uyeGosterButton.Click += new System.EventHandler(this.uyeGosterButton_Click);
            // 
            // geriButton
            // 
            this.geriButton.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.geriButton.Location = new System.Drawing.Point(572, 199);
            this.geriButton.Name = "geriButton";
            this.geriButton.Size = new System.Drawing.Size(228, 44);
            this.geriButton.TabIndex = 42;
            this.geriButton.Text = "Geri";
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.Click += new System.EventHandler(this.geriButton_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-1, 1);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(801, 193);
            this.dataGridView1.TabIndex = 41;
            // 
            // personelGuncelleButton
            // 
            this.personelGuncelleButton.Location = new System.Drawing.Point(290, 394);
            this.personelGuncelleButton.Name = "personelGuncelleButton";
            this.personelGuncelleButton.Size = new System.Drawing.Size(228, 44);
            this.personelGuncelleButton.TabIndex = 54;
            this.personelGuncelleButton.Text = "PERSONEL GÜNCELLE";
            this.personelGuncelleButton.UseVisualStyleBackColor = true;
            this.personelGuncelleButton.Click += new System.EventHandler(this.personelGuncelleButton_Click_1);
            // 
            // PersonelIslemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(802, 453);
            this.Controls.Add(this.personelGuncelleButton);
            this.Controls.Add(this.sifreTekrarTextBox);
            this.Controls.Add(this.sifreTextBox);
            this.Controls.Add(this.kullaniciAdiTextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.adSoytextBox);
            this.Controls.Add(this.personelEkleButton);
            this.Controls.Add(this.personelSilButton);
            this.Controls.Add(this.uyeGosterButton);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.dataGridView1);
            this.Name = "PersonelIslemleri";
            this.Text = "PersonelIslemleri";
            this.Load += new System.EventHandler(this.PersonelIslemleri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox sifreTekrarTextBox;
        private System.Windows.Forms.TextBox sifreTextBox;
        private System.Windows.Forms.TextBox kullaniciAdiTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox adSoytextBox;
        private System.Windows.Forms.Button personelEkleButton;
        private System.Windows.Forms.Button personelSilButton;
        private System.Windows.Forms.Button uyeGosterButton;
        private System.Windows.Forms.Button geriButton;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button personelGuncelleButton;
    }
}
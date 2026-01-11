using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace kutuphane
{
    public partial class PersonelIslemleri : Form
    {
        public PersonelIslemleri()
        {
            InitializeComponent();
        }
        string path = @"Server=BULUT\SQLEXPRESS06;Database=Kutuphane1;Trusted_Connection=True;";
        SqlConnection con = null;
        
        public void personelGetir()
        {
            try
            {
                con = new SqlConnection(path);
                string göster = "SELECT*FROM Personel";
                SqlCommand cmd = new SqlCommand(göster, con);
                SqlDataAdapter dt = new SqlDataAdapter(cmd);
                DataSet veriseti = new DataSet();
                dt.Fill(veriseti, "Personel");
                dataGridView1.DataSource = veriseti.Tables["Personel"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: "+ex); 
            }

            
            
        }

        private void uyeGosterButton_Click(object sender, EventArgs e)
        {
            personelGetir();
        }

        private void uyeEkleButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(string.IsNullOrEmpty(adSoytextBox.Text) || string.IsNullOrEmpty(kullaniciAdiTextBox.Text) || string.IsNullOrEmpty(sifreTextBox.Text) || string.IsNullOrEmpty(sifreTekrarTextBox.Text)))
                {
                    if (sifreTextBox.Text == sifreTekrarTextBox.Text)
                    {
                        con = new SqlConnection(path);
                        con.Open();
                        string sorgu = "SELECT COUNT(*) FROM Personel WHERE KullaniciAdi = @kadi AND Sifre = @sifre";
                        SqlCommand komut = new SqlCommand(sorgu, con);
                        komut.Parameters.AddWithValue("@kadi",kullaniciAdiTextBox.Text);
                        komut.Parameters.AddWithValue("@sifre",sifreTekrarTextBox.Text);
                        
                        int count = (int)komut.ExecuteNonQuery();

                        if (count>0)
                        {
                            MessageBox.Show("personel zaten var");
                        }
                        else
                        {
                            string ekle = "INSERT INTO Personel (AdSoyad, KullaniciAdi, Sifre) VALUES (@AdSoyad, @KullaniciAdi, @Sifre)";
                            komut= new SqlCommand(ekle, con);
                            komut.Parameters.AddWithValue("@AdSoyad", adSoytextBox.Text);
                            komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdiTextBox.Text);
                            komut.Parameters.AddWithValue("@Sifre", sifreTextBox.Text);
                           
                            int affectedRows = komut.ExecuteNonQuery(); // ← Bu doğru kullanım

                            if (affectedRows > 0)
                            {
                                MessageBox.Show("Kayıt Eklendi");
                            }
                            else
                            {
                                MessageBox.Show("Kayıt Eklenemedi!!!");
                            }
                        }
                            
                    }
                    else
                        MessageBox.Show("ŞİFRELER AYNI DEĞİL");
                }
                else
                    MessageBox.Show("BOŞLUKLARI DOLDUR");
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA"+ex);
            }
        }

        private void geriButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
        }

        private void personelSilButton_Click(object sender, EventArgs e) 
        {
            if (dataGridView1.CurrentRow != null)
            {
                string secilenKullaniciAdi = dataGridView1.CurrentRow.Cells["KullaniciAdi"].Value.ToString();

                DialogResult sonuc = MessageBox.Show("Seçilen üye silinecek. Emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(path))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Personel WHERE KullaniciAdi = @KullaniciAdi", conn);
                        cmd.Parameters.AddWithValue("@KullaniciAdi", secilenKullaniciAdi);

                        conn.Open();
                        int silinen = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (silinen > 0)
                        {
                            MessageBox.Show("Üye başarıyla silindi.");
                            personelGetir(); // GridView'ı yenile
                        }
                        else
                        {
                            MessageBox.Show("Silinecek kayıt bulunamadı.");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir satır seçin.");
            }
        }
       
        private void PersonelIslemleri_Load(object sender, EventArgs e)
        {
        }

        private void personelGuncelleButton_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string exKullaniciADİ = dataGridView1.CurrentRow.Cells["KullaniciAdi"].Value.ToString();

                using (SqlConnection conn = new SqlConnection(path))
                {
                    conn.Open();
                    string sorgu = @"UPDATE Personel 
                             SET AdSoyad = @AdSoyad, 
                                KullaniciAdi  = @KullaniciAdi, 
                                 Sifre = @Sifre, 

                             WHERE KullaniciAdi = @KullaniciAdi";

                    using (SqlCommand komut = new SqlCommand(sorgu, conn))
                    {
                        komut.Parameters.AddWithValue("@AdSoyad", adSoytextBox.Text);
                        komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdiTextBox.Text);
                        komut.Parameters.AddWithValue("@Sifre", sifreTextBox.Text);
                        int sonuc = komut.ExecuteNonQuery();
                        if (sonuc > 0)
                        {
                            MessageBox.Show("Üye başarıyla güncellendi.");
                            personelGetir(); // Tabloyu güncelle
                        }
                        else
                        {
                            MessageBox.Show("Güncelleme başarısız.");
                        }
                    }
                }
            }
        }
    }
}

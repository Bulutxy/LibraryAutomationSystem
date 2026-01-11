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
using System.IO;
namespace kutuphane
{
    public partial class UyeIslemleri : Form
    {
        public UyeIslemleri()
        {
            InitializeComponent();
        }

        string path = @"Server=BULUT\SQLEXPRESS06;Database=Kutuphane1;Trusted_Connection=True;";

        private void Uyeler_Load(object sender, EventArgs e)
        {
          
        }

        private void UyeleriYukle()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(path))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Uyeler", con);
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataSet veriseti = new DataSet();
                    adp.Fill(veriseti, "Uyeler");

                    dataGridView1.DataSource = veriseti.Tables["Uyeler"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }         

        private void cikisButton_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 fm= new Form1();
            fm.ShowDialog(); 
        }

        private void geriButton_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm fm= new MainForm();
            fm.ShowDialog();
        }

        private void uyeGosterButton_Click(object sender, EventArgs e)
        {
            UyeleriYukle();
        }

        private void uyeEkleButton_Click(object sender, EventArgs e)
        {
            if (adSoytextBox.Text == string.Empty || tcNotextBox.Text == string.Empty || telefonBox.Text == string.Empty || emailBox.Text == string.Empty || adrestextBox.Text == string.Empty)
            {
                MessageBox.Show("BOŞLUKLARI DOLDUR");
            }
            else
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(path))
                    {
                        connection.Open(); // ← Bağlantıyı açmayı unutmayın

                        string ekle = "INSERT INTO Uyeler(AdSoyad, TCNo, Telefon, Email, Adres) VALUES(@AdSoyad, @TCNo, @Telefon, @Email, @Adres)";
                        SqlCommand komut = new SqlCommand(ekle, connection);
                        komut.Parameters.AddWithValue("@AdSoyad", adSoytextBox.Text);
                        komut.Parameters.AddWithValue("@TCNo", tcNotextBox.Text);
                        komut.Parameters.AddWithValue("@Telefon", telefonBox.Text);
                        komut.Parameters.AddWithValue("@Email", emailBox.Text);
                        komut.Parameters.AddWithValue("@Adres", adrestextBox.Text);

                        int affectedRows = komut.ExecuteNonQuery(); // ← Bu doğru kullanım

                        if (affectedRows > 0)
                        {
                            adSoytextBox.Text = string.Empty;
                            tcNotextBox.Text = string.Empty;
                            telefonBox.Text = string.Empty;
                            emailBox.Text = string.Empty;
                            adrestextBox.Text = string.Empty;
                            MessageBox.Show("Kayıt Eklendi");
                        }
                        else
                        {
                            MessageBox.Show("Kayıt Eklenemedi!!!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }

        }

        private void uyeGuncelleButton_Click(object sender, EventArgs e)
        {
            if (adSoytextBox.Text == string.Empty || tcNotextBox.Text == string.Empty || telefonBox.Text == string.Empty || emailBox.Text == string.Empty || adrestextBox.Text == string.Empty)
            {
                MessageBox.Show("BOŞLUKLARI DOLDUR");
            }
            else
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string eskiTCNo = dataGridView1.CurrentRow.Cells["TCNo"].Value.ToString();

                    using (SqlConnection conn = new SqlConnection(path))
                    {
                        conn.Open();

                        string sorgu = @"UPDATE Uyeler 
                             SET AdSoyad = @AdSoyad, 
                                 TCNo = @TCNo, 
                                 Telefon = @Telefon, 
                                 Email = @Email, 
                                 Adres = @Adres
                             WHERE TCNo = @EskiTCNo";

                        using (SqlCommand komut = new SqlCommand(sorgu, conn))
                        {
                            komut.Parameters.AddWithValue("@AdSoyad", adSoytextBox.Text);
                            komut.Parameters.AddWithValue("@TCNo", tcNotextBox.Text);
                            komut.Parameters.AddWithValue("@Telefon", telefonBox.Text);
                            komut.Parameters.AddWithValue("@Email", emailBox.Text);
                            komut.Parameters.AddWithValue("@Adres", adrestextBox.Text);
                            komut.Parameters.AddWithValue("@EskiTCNo", eskiTCNo); // Güncellenmeden önceki TCNo

                            int sonuc = komut.ExecuteNonQuery();

                            if (sonuc > 0)
                            {
                                MessageBox.Show("Üye başarıyla güncellendi.");
                                UyeleriYukle(); // Tabloyu güncelle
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

        private void uyeSilButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string secilenTC = dataGridView1.CurrentRow.Cells["TCNo"].Value.ToString();

                DialogResult sonuc = MessageBox.Show("Seçilen üye silinecek. Emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(path))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Uyeler WHERE TCNo = @tc", conn);
                        cmd.Parameters.AddWithValue("@tc", secilenTC);

                        conn.Open();
                        int silinen = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (silinen > 0)
                        {
                            MessageBox.Show("Üye başarıyla silindi.");
                            UyeleriYukle(); // GridView'ı yenile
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
    }
}
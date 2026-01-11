using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kutuphane
{
    public partial class KitapIslemleri : Form
    {
        public KitapIslemleri()
        {
            InitializeComponent();
        }
        string path = @"Server=BULUT\SQLEXPRESS06;Database=Kutuphane1;Trusted_Connection=True;";

        private void kitapGoster()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(path))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Kitaplar", con);
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataSet veriseti = new DataSet();
                    adp.Fill(veriseti, "Kitaplar");

                    dataGridView1.DataSource = veriseti.Tables["Kitaplar"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void konuGetir()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(path))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM KitapKonuları", con);
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataSet veriseti = new DataSet();
                    adp.Fill(veriseti, "KitapKonuları");

                    dataGridView2.DataSource = veriseti.Tables["KitapKonuları"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void geriButton_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mf = new MainForm();
            mf.ShowDialog();
        }

        private void kitapGosterButton_Click(object sender, EventArgs e)
        {
            kitapGoster();
            konuGetir();
        }

        private void kitapEkleButton_Click(object sender, EventArgs e)
        {
            foreach(Control item in this.Controls)
            {
                if (item is TextBox)
                {
                    if (!(string.IsNullOrEmpty(item.Text)))
                    {
                        try
                        {
                            SqlConnection con = new SqlConnection(path);
                            string ekle = "insert intoINSERT INTO Kitaplar (KitapAdi,Yazar,Yayinevi,SayfaSayisi,ISBN,Stok,KonuID) VALUES(@KitapAdi,@Yazar,@Yayinevi,@SayfaSayisi,@ISBN,@Stok,@KonuID)";
                            SqlCommand cmd = new SqlCommand(ekle, con);

                            cmd.Parameters.AddWithValue("@KitapAdi", kitapAdiTextBox.Text);
                            cmd.Parameters.AddWithValue("@Yazar", yazarAdiTextBox.Text);
                            cmd.Parameters.AddWithValue("@Yayinevi", yayıneviTextBox.Text);
                            cmd.Parameters.AddWithValue("@SayfaSayisi", sayfaSayisiTextBox.Text);
                            cmd.Parameters.AddWithValue("@ISBN", iSBNTextBox.Text);
                            cmd.Parameters.AddWithValue("@Stok", stokSayisiTextBox.Text);
                            cmd.Parameters.AddWithValue("@KonuID", konusuTextBox.Text);



                            int etkilenen = (int)cmd.ExecuteNonQuery();
                            if (etkilenen < 0)
                            {
                                kitapGoster();
                                konuGetir();
                                MessageBox.Show("kayıt eklendi");
                                break;
                            }

                            else
                            {
                                MessageBox.Show("kayıt eklenemedi");
                                break;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("HATA: " + ex);
                            break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("BOŞLUKLARI DOLDUR");
                        break;
                    }

                }
            }
            
        }

        private void kitapGuncelleButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                try
                {
                    SqlConnection con = new SqlConnection(path);
                    string guncelle = "update Kitaplar Set KitapAdi=@KitapAdi,Yazar=@Yazar,Yayinevi=@Yayinevi,SayfaSayisi=@SayfaSayisi,ISBN=@ISBN,Stok=@Stok,KonuID=@KonuID Where KitapID=@KitapID";
                    SqlCommand cmd = new SqlCommand(guncelle, con);
                    int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
                    cmd.Parameters.AddWithValue("@KitapID", id);
                    cmd.Parameters.AddWithValue("@KitapAdi", kitapAdiTextBox.Text);
                    cmd.Parameters.AddWithValue("@Yazar", yazarAdiTextBox.Text);
                    cmd.Parameters.AddWithValue("@Yayinevi", yayıneviTextBox.Text);
                    cmd.Parameters.AddWithValue("@SayfaSayisi", sayfaSayisiTextBox.Text);
                    cmd.Parameters.AddWithValue("@ISBN", iSBNTextBox.Text);
                    cmd.Parameters.AddWithValue("@KonuID", konusuTextBox.Text);
                    int sayı = (int)cmd.ExecuteNonQuery();
                    if (sayı > 0)
                    {
                        kitapGoster();
                        konuGetir();
                        MessageBox.Show("güncellendi");
                    }
                    else
                        MessageBox.Show("güncellenemedi");
                }
                catch (Exception ex)
                {

                    MessageBox.Show("HATA: " + ex);
                }

            }
            else
                MessageBox.Show("satır seç");

        }

        private void kitapSilButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string isbn = dataGridView1.CurrentRow.Cells["ISBN"].Value.ToString();

                DialogResult sonuc = MessageBox.Show("Seçilen üye silinecek. Emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.Yes)
                {
                    try
                    {
                        SqlConnection con = new SqlConnection(path);
                        con.Open();
                        string sil = "delete from Kitaplar where ISBN=@ISBN";
                        SqlCommand cmd = new SqlCommand(sil, con);


                        cmd.Parameters.AddWithValue("@ISBN", isbn);
                        int sayı = (int)cmd.ExecuteNonQuery();

                        if (sayı > 0)
                        {
                            kitapGoster();
                            konuGetir();
                            MessageBox.Show("SİLME İŞLEMİ TAMAM");
                        }
                        else
                            MessageBox.Show("SİLİNEMEDİ");
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("HATA: " + ex);
                    }
                }
                else
                    MessageBox.Show("SATIR SEÇ");
            }
            else
                MessageBox.Show("İŞLEM İPTAL");


        }
    }
}

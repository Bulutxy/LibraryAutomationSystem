using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kutuphane
{
    public partial class sifreYenileForm : Form
    {
        public sifreYenileForm()
        {
            InitializeComponent();
        }

        private void sifreYenileForm_Load(object sender, EventArgs e)
        {

        }

        private void anaEkranaDönbutton_Click(object sender, EventArgs e)
        {
            this.Close();
            //Form1 form1 = new Form1();
            //form1.ShowDialog();
        }

        private void kaydetButton_Click(object sender, EventArgs e)
        {
            string adi=isimTextbox.Text;
            string kullaniciAdi=KullaniciAdiTextbox.Text;
            string yeniSifre=yeniSifreTextbox.Text;
            string yeniSifreTekrar=yeniSifreTekrarTextbox.Text;
            if (adi == string.Empty || kullaniciAdi == string.Empty || yeniSifre == string.Empty || yeniSifreTekrar == string.Empty)
            {
                MessageBox.Show("Boş yerleri doldurunuz...");
            }  
            if (yeniSifre==yeniSifreTekrar)
            {
                string path = @"Server=BULUT\SQLEXPRESS06;Database=Kutuphane1;Trusted_Connection=True;";
                try
                {
                    using (SqlConnection conn = new SqlConnection(path))
                    {
                        conn.Open();
                        string sql = "SELECT COUNT(*) FROM Personel WHERE KullaniciAdi = @kadi  AND AdSoyad=@adi";
                        SqlCommand cmd = new SqlCommand(sql,conn);
                        cmd.Parameters.AddWithValue("@kadi",kullaniciAdi);
                        cmd.Parameters.AddWithValue("@adi",adi);
                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            try
                            {                                 
                                sql = "UPDATE Personel SET Sifre=@Sifre  WHERE KullaniciAdi=@kadi";
                                cmd = new SqlCommand(sql, conn);
                                cmd.Parameters.AddWithValue("@kadi",kullaniciAdi);
                                cmd.Parameters.AddWithValue("@Sifre",yeniSifre);
                                MessageBox.Show("İşlem Başarılı");
                                cmd.ExecuteNonQuery();
                                this.Hide();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Hata: " + ex.Message);
                            }                
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya İsim bulunamadı!!!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            else
                MessageBox.Show("şifreler aynı olmak zorundadır");
        }

    }
}
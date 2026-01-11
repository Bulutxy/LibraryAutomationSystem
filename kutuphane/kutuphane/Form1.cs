using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace kutuphane
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        string path = @"Server=BULUT\SQLEXPRESS06;Database=Kutuphane1;Trusted_Connection=True;";
        private void Form1_Load(object sender, EventArgs e)
        {
            
            textSifre.UseSystemPasswordChar = true;
            // textBox2.PasswordChar = '*';  //istediğini belirle
            textKullanici.KeyDown += textKullanici_KeyDown;


            

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                textSifre.UseSystemPasswordChar = false;
            else
                textSifre.UseSystemPasswordChar = true;
        }

        private void textKullanici_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Enter sesi çıkmasın
                textSifre.Focus();          // 2. textbox'a geç
            }
        }

        private void sifremiUnuttumButton_Click(object sender, EventArgs e)
        {
            sifreYenileForm sifreYenileForm = new sifreYenileForm();
            sifreYenileForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string kullaniciAdi = textKullanici.Text.Trim();
            string sifre = textSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.");
                return;
            }
            else
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(path))
                    {
                        conn.Open();
                        string sql = "SELECT COUNT(*) FROM Personel WHERE KullaniciAdi = @kadi AND Sifre = @sifre";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);


                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Giriş başarılı!");

                            this.Hide();

                            MainForm anaForm = new MainForm();
                            anaForm.Show();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }



        }

        private void cikisButton_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("EMİN MİSİNİZ ?", "ÇIKIŞ ONAYI", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(sonuc==DialogResult.Yes)
            {
                this.Close();
            }
            else
                MessageBox.Show("iptal edildi");
        }
    }
}
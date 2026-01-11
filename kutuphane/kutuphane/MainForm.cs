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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form = new Form1();
            form.ShowDialog();
        }

        private void uyeGoruntuleButton_Click(object sender, EventArgs e)
        {
            this.Close();
            UyeIslemleri uyeler = new UyeIslemleri();
            uyeler.ShowDialog();          
        }

        private void kitapİslemleri_Click(object sender, EventArgs e)
        {
            this.Close();
            KitapIslemleri k=new KitapIslemleri();
            k.ShowDialog();
        }

        private void personelIslemleri_Click(object sender, EventArgs e)
        {
            this.Close();
            PersonelIslemleri personel = new PersonelIslemleri();
            personel.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //try
            //{
            //    string resimyolu = @"C:\Users\bulut\OneDrive\Desktop\Kütüphane\verisi\image\anasayfa.jpg";

            //    if (File.Exists(resimyolu))
            //    {
            //        this.BackgroundImage = Image.FromFile(resimyolu);
            //        this.BackgroundImageLayout = ImageLayout.Tile;
            //    }
            //    else
            //    {
            //        MessageBox.Show("Resim dosyası bulunamadı: " + resimyolu);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Hata: " + ex.Message);
            //}
        }
    }
}
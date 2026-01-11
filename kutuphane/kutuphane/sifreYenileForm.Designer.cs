namespace kutuphane
{
    partial class sifreYenileForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.isimTextbox = new System.Windows.Forms.TextBox();
            this.KullaniciAdiTextbox = new System.Windows.Forms.TextBox();
            this.yeniSifreTextbox = new System.Windows.Forms.TextBox();
            this.yeniSifreTekrarTextbox = new System.Windows.Forms.TextBox();
            this.kaydetButton = new System.Windows.Forms.Button();
            this.anaEkranaDönbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "İsminiz";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Kullanıcı Adınız:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Yeni Şifre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Yeni Şifre Tekrar";
            // 
            // isimTextbox
            // 
            this.isimTextbox.Location = new System.Drawing.Point(172, 51);
            this.isimTextbox.Name = "isimTextbox";
            this.isimTextbox.Size = new System.Drawing.Size(147, 22);
            this.isimTextbox.TabIndex = 4;
            // 
            // KullaniciAdiTextbox
            // 
            this.KullaniciAdiTextbox.Location = new System.Drawing.Point(172, 87);
            this.KullaniciAdiTextbox.Name = "KullaniciAdiTextbox";
            this.KullaniciAdiTextbox.Size = new System.Drawing.Size(147, 22);
            this.KullaniciAdiTextbox.TabIndex = 5;
            // 
            // yeniSifreTextbox
            // 
            this.yeniSifreTextbox.Location = new System.Drawing.Point(172, 120);
            this.yeniSifreTextbox.Name = "yeniSifreTextbox";
            this.yeniSifreTextbox.Size = new System.Drawing.Size(147, 22);
            this.yeniSifreTextbox.TabIndex = 6;
            // 
            // yeniSifreTekrarTextbox
            // 
            this.yeniSifreTekrarTextbox.Location = new System.Drawing.Point(172, 154);
            this.yeniSifreTekrarTextbox.Name = "yeniSifreTekrarTextbox";
            this.yeniSifreTekrarTextbox.Size = new System.Drawing.Size(147, 22);
            this.yeniSifreTekrarTextbox.TabIndex = 7;
            // 
            // kaydetButton
            // 
            this.kaydetButton.BackColor = System.Drawing.Color.DarkCyan;
            this.kaydetButton.Location = new System.Drawing.Point(172, 199);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Size = new System.Drawing.Size(147, 42);
            this.kaydetButton.TabIndex = 8;
            this.kaydetButton.Text = "Kaydet";
            this.kaydetButton.UseVisualStyleBackColor = false;
            this.kaydetButton.Click += new System.EventHandler(this.kaydetButton_Click);
            // 
            // anaEkranaDönbutton
            // 
            this.anaEkranaDönbutton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.anaEkranaDönbutton.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.anaEkranaDönbutton.Location = new System.Drawing.Point(12, 284);
            this.anaEkranaDönbutton.Margin = new System.Windows.Forms.Padding(8);
            this.anaEkranaDönbutton.Name = "anaEkranaDönbutton";
            this.anaEkranaDönbutton.Size = new System.Drawing.Size(307, 45);
            this.anaEkranaDönbutton.TabIndex = 9;
            this.anaEkranaDönbutton.Text = "Ana Ekrana Dön";
            this.anaEkranaDönbutton.UseVisualStyleBackColor = false;
            this.anaEkranaDönbutton.Click += new System.EventHandler(this.anaEkranaDönbutton_Click);
            // 
            // sifreYenileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkBlue;
            this.ClientSize = new System.Drawing.Size(335, 349);
            this.Controls.Add(this.anaEkranaDönbutton);
            this.Controls.Add(this.kaydetButton);
            this.Controls.Add(this.yeniSifreTekrarTextbox);
            this.Controls.Add(this.yeniSifreTextbox);
            this.Controls.Add(this.KullaniciAdiTextbox);
            this.Controls.Add(this.isimTextbox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "sifreYenileForm";
            this.Text = "sifreYenileForm";
            this.Load += new System.EventHandler(this.sifreYenileForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox isimTextbox;
        private System.Windows.Forms.TextBox KullaniciAdiTextbox;
        private System.Windows.Forms.TextBox yeniSifreTextbox;
        private System.Windows.Forms.TextBox yeniSifreTekrarTextbox;
        private System.Windows.Forms.Button kaydetButton;
        private System.Windows.Forms.Button anaEkranaDönbutton;
    }
}
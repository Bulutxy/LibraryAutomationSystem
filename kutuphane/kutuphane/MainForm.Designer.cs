namespace kutuphane
{
    partial class MainForm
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
            this.uyeVeKitapGoruntuleButton = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.kitapİslemleri = new System.Windows.Forms.Button();
            this.personelIslemleri = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // uyeVeKitapGoruntuleButton
            // 
            this.uyeVeKitapGoruntuleButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.uyeVeKitapGoruntuleButton.ForeColor = System.Drawing.Color.Navy;
            this.uyeVeKitapGoruntuleButton.Location = new System.Drawing.Point(12, 35);
            this.uyeVeKitapGoruntuleButton.Name = "uyeVeKitapGoruntuleButton";
            this.uyeVeKitapGoruntuleButton.Size = new System.Drawing.Size(505, 45);
            this.uyeVeKitapGoruntuleButton.TabIndex = 3;
            this.uyeVeKitapGoruntuleButton.Text = "Üye İşlemleri";
            this.uyeVeKitapGoruntuleButton.UseVisualStyleBackColor = true;
            this.uyeVeKitapGoruntuleButton.Click += new System.EventHandler(this.uyeGoruntuleButton_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.DarkRed;
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button6.Location = new System.Drawing.Point(12, 375);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(505, 45);
            this.button6.TabIndex = 5;
            this.button6.Text = "Çıkış Yap";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // kitapİslemleri
            // 
            this.kitapİslemleri.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapİslemleri.Location = new System.Drawing.Point(12, 175);
            this.kitapİslemleri.Name = "kitapİslemleri";
            this.kitapİslemleri.Size = new System.Drawing.Size(505, 45);
            this.kitapİslemleri.TabIndex = 6;
            this.kitapİslemleri.Text = "Kitap İşlemleri";
            this.kitapİslemleri.UseVisualStyleBackColor = true;
            this.kitapİslemleri.Click += new System.EventHandler(this.kitapİslemleri_Click);
            // 
            // personelIslemleri
            // 
            this.personelIslemleri.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.personelIslemleri.Location = new System.Drawing.Point(12, 100);
            this.personelIslemleri.Name = "personelIslemleri";
            this.personelIslemleri.Size = new System.Drawing.Size(505, 45);
            this.personelIslemleri.TabIndex = 9;
            this.personelIslemleri.Text = "Personel İşlemleri";
            this.personelIslemleri.UseVisualStyleBackColor = true;
            this.personelIslemleri.Click += new System.EventHandler(this.personelIslemleri_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(542, 453);
            this.Controls.Add(this.personelIslemleri);
            this.Controls.Add(this.kitapİslemleri);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.uyeVeKitapGoruntuleButton);
            this.ForeColor = System.Drawing.Color.DarkBlue;
            this.Name = "MainForm";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button uyeVeKitapGoruntuleButton;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button kitapİslemleri;
        private System.Windows.Forms.Button personelIslemleri;
    }
}
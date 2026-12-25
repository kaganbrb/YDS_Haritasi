using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;
using YDS_Haritasi.Models;

namespace YDS_Haritasi.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtKullaniciAdi = null!;
        private TextBox txtSifre = null!;
        private Button btnGiris = null!;
        private Button btnKayitOl = null!;
        private Label lblDurum = null!;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form Genel Ayarları
            this.Text = "YDS HARİTASI - Giriş";
            this.Size = new Size(420, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Üst Başlık Paneli
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.FromArgb(28, 45, 82)
            };

            Label lblBaslik = new Label
            {
                Text = "YDS HARİTASI",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 65,
                Padding = new Padding(0, 15, 0, 0)
            };

            Label lblAltBaslik = new Label
            {
                Text = "Online Sınav ve Soru Bankası Yönetim Sistemi",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 215, 240),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Fill
            };

            pnlHeader.Controls.Add(lblAltBaslik);
            pnlHeader.Controls.Add(lblBaslik);

            // Kullanıcı Adı
            Label lblKullanici = new Label
            {
                Text = "Kullanıcı Adı",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(55, 140),
                AutoSize = true
            };

            txtKullaniciAdi = new TextBox
            {
                Location = new Point(55, 168),
                Size = new Size(295, 30),
                Font = new Font("Segoe UI", 11)
            };

            // Şifre
            Label lblSifre = new Label
            {
                Text = "Şifre",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(55, 215),
                AutoSize = true
            };

            txtSifre = new TextBox
            {
                Location = new Point(55, 243),
                Size = new Size(295, 30),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●'
            };

            // Giriş Yap Butonu
            btnGiris = new Button
            {
                Text = "GİRİŞ YAP",
                Location = new Point(55, 300),
                Size = new Size(295, 42),
                BackColor = Color.FromArgb(28, 45, 82),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

            // Kayıt Ol Butonu
            btnKayitOl = new Button
            {
                Text = "Yeni Hesap Oluştur (Öğrenci)",
                Location = new Point(55, 355),
                Size = new Size(295, 36),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(28, 45, 82),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKayitOl.FlatAppearance.BorderColor = Color.FromArgb(28, 45, 82);
            btnKayitOl.Click += BtnKayitOl_Click;

            // Durum / Hata Mesajı
            lblDurum = new Label
            {
                Text = "Varsayılan: admin / 1234  |  ahmet / 1234",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(55, 405),
                Size = new Size(295, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Enter tuşu ile giriş yapabilmek için
            this.AcceptButton = btnGiris;

            // Kontrolleri Forma Ekle
            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblKullanici);
            this.Controls.Add(txtKullaniciAdi);
            this.Controls.Add(lblSifre);
            this.Controls.Add(txtSifre);
            this.Controls.Add(btnGiris);
            this.Controls.Add(btnKayitOl);
            this.Controls.Add(lblDurum);
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Lütfen kullanıcı adı ve şifrenizi girin.";
                return;
            }

            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT Id, AdSoyad, KullaniciAdi, Rol FROM Kullanicilar WHERE KullaniciAdi = @kadi AND Sifre = @sifre";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kadi", kadi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var kullanici = new Kullanici
                            {
                                Id = reader.GetInt32(0),
                                AdSoyad = reader.GetString(1),
                                KullaniciAdi = reader.GetString(2),
                                Rol = reader.GetString(3)
                            };

                            this.Hide();
                            var mainForm = new MainForm(kullanici);
                            mainForm.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            lblDurum.ForeColor = Color.Crimson;
                            lblDurum.Text = "Hatalı kullanıcı adı veya şifre!";
                        }
                    }
                }
            }
        }

        private void BtnKayitOl_Click(object? sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Kayıt için yukarıya kullanıcı adı ve şifre yazın.";
                return;
            }

            try
            {
                using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre, Rol) VALUES (@ad, @kadi, @sifre, 'Ogrenci')";
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", kadi);
                        cmd.Parameters.AddWithValue("@kadi", kadi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.ExecuteNonQuery();
                    }
                }

                lblDurum.ForeColor = Color.ForestGreen;
                lblDurum.Text = "Kayıt başarılı! Şimdi Giriş Yapabilirsiniz.";
            }
            catch (SqliteException)
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Bu kullanıcı adı zaten alınmış.";
            }
        }
    }
}

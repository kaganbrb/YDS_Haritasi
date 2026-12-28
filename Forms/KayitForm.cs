using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;

namespace YDS_Haritasi.Forms
{
    public class KayitForm : Form
    {
        private TextBox txtAdSoyad = null!;
        private TextBox txtKullaniciAdi = null!;
        private TextBox txtSifre = null!;
        private TextBox txtSifreTekrar = null!;
        private Button btnKaydet = null!;
        private Button btnIptal = null!;
        private Label lblDurum = null!;

        public string KayitliKullaniciAdi { get; private set; } = string.Empty;

        public KayitForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI - Yeni Öğrenci Kaydı";
            this.Size = new Size(420, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(28, 45, 82)
            };

            Label lblBaslik = new Label
            {
                Text = "YENİ HESAP OLUŞTUR",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(0, 12, 0, 0)
            };

            Label lblAltBaslik = new Label
            {
                Text = "Öğrenci hesabı bilgilerinizi eksiksiz girin",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 215, 240),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Fill
            };

            pnlHeader.Controls.Add(lblAltBaslik);
            pnlHeader.Controls.Add(lblBaslik);

            // Ad Soyad
            Label lblAdSoyad = YeniLabel("Ad Soyad", 115);
            txtAdSoyad = YeniTextBox(141, false);

            // Kullanıcı Adı
            Label lblKullanici = YeniLabel("Kullanıcı Adı", 183);
            txtKullaniciAdi = YeniTextBox(209, false);

            // Şifre
            Label lblSifre = YeniLabel("Şifre", 251);
            txtSifre = YeniTextBox(277, true);

            // Şifre Tekrar
            Label lblSifreTekrar = YeniLabel("Şifre Tekrar", 319);
            txtSifreTekrar = YeniTextBox(345, true);

            // Kayıt Ol Butonu
            btnKaydet = new Button
            {
                Text = "KAYIT OL",
                Location = new Point(55, 398),
                Size = new Size(295, 42),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            // Vazgeç Butonu
            btnIptal = new Button
            {
                Text = "Giriş Ekranına Dön",
                Location = new Point(55, 450),
                Size = new Size(295, 34),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(28, 45, 82),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderColor = Color.FromArgb(28, 45, 82);
            btnIptal.Click += (s, e) => this.Close();

            // Durum Mesajı
            lblDurum = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.Crimson,
                Location = new Point(40, 492),
                Size = new Size(325, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            this.AcceptButton = btnKaydet;

            this.Controls.AddRange(new Control[]
            {
                pnlHeader,
                lblAdSoyad, txtAdSoyad,
                lblKullanici, txtKullaniciAdi,
                lblSifre, txtSifre,
                lblSifreTekrar, txtSifreTekrar,
                btnKaydet, btnIptal, lblDurum
            });
        }

        private Label YeniLabel(string metin, int y)
        {
            return new Label
            {
                Text = metin,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(55, y),
                AutoSize = true
            };
        }

        private TextBox YeniTextBox(int y, bool sifreMi)
        {
            var txt = new TextBox
            {
                Location = new Point(55, y),
                Size = new Size(295, 30),
                Font = new Font("Segoe UI", 11)
            };
            if (sifreMi) txt.PasswordChar = '●';
            return txt;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string sifreTekrar = txtSifreTekrar.Text.Trim();

            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Lütfen tüm alanları doldurun.";
                return;
            }

            if (sifre != sifreTekrar)
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Şifreler birbiriyle eşleşmiyor!";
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
                        cmd.Parameters.AddWithValue("@ad", adSoyad);
                        cmd.Parameters.AddWithValue("@kadi", kadi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.ExecuteNonQuery();
                    }
                }

                KayitliKullaniciAdi = kadi;
                MessageBox.Show("Hesabınız oluşturuldu! Şimdi giriş yapabilirsiniz.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Bu kullanıcı adı zaten alınmış.";
            }
            catch (Exception ex)
            {
                lblDurum.ForeColor = Color.Crimson;
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
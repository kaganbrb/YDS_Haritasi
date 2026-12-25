using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;
using YDS_Haritasi.Models;

namespace YDS_Haritasi.Forms
{
    public class MainForm : Form
    {
        private readonly Kullanici _aktifKullanici;
        private Label lblSoruSayisi = null!;
        private Label lblKategoriSayisi = null!;
        private Label lblSinavSayisi = null!;

        public MainForm(Kullanici kullanici)
        {
            _aktifKullanici = kullanici;
            InitializeComponent();
            IstatistikleriYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI - Ana Menü";
            this.Size = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Yan Menü (Sidebar)
            Panel pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(28, 45, 82)
            };

            Label lblLogo = new Label
            {
                Text = "YDS HARİTASI",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Label lblKullaniciBilgi = new Label
            {
                Text = $"{_aktifKullanici.AdSoyad}\n({_aktifKullanici.Rol})",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 215, 240),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            Panel pnlCizgi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(60, 80, 125)
            };

            // 1. Tam Deneme (80 Soru - 180 dk)
            Button btnSinavBasla = MenuButonuOlustur("📝  Tam Deneme (80 Soru)", 150);
            btnSinavBasla.Click += (s, e) =>
            {
                new SinavForm(_aktifKullanici).ShowDialog();
                IstatistikleriYukle();
            };

            // 2. Kategori Mini Deneme
            Button btnMini = MenuButonuOlustur("🎯  Kategori Mini Deneme", 200);
            btnMini.Click += (s, e) =>
            {
                var dlg = new Form
                {
                    Text = "Kategori Seç",
                    Size = new Size(300, 150),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var cmb = new ComboBox
                {
                    Location = new Point(25, 20),
                    Size = new Size(235, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmb.Items.AddRange(new object[]
                {
                    "Vocabulary",
                    "Grammar",
                    "Cloze Test",
                    "Sentence Completion",
                    "Translation",
                    "Reading"
                });
                cmb.SelectedIndex = 0;

                var ok = new Button
                {
                    Text = "Başlat",
                    Location = new Point(25, 60),
                    Size = new Size(235, 34),
                    BackColor = Color.FromArgb(28, 45, 82),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.OK
                };
                ok.FlatAppearance.BorderSize = 0;

                dlg.Controls.AddRange(new Control[] { cmb, ok });
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    new SinavForm(_aktifKullanici, kategoriFiltre: cmb.SelectedItem?.ToString()).ShowDialog();
                    IstatistikleriYukle();
                }
            };

            // 3. Yanlışlarımı Tekrar Çöz
            Button btnYanlislar = MenuButonuOlustur("🔁  Yanlışlarımı Çöz", 250);
            btnYanlislar.Click += (s, e) =>
            {
                new SinavForm(_aktifKullanici, sadeceYanlislar: true).ShowDialog();
                IstatistikleriYukle();
            };

            // 4. Geçmiş Sonuçlarım & Başarı Grafiği
            Button btnSonuclar = MenuButonuOlustur("📊  Geçmiş Sonuçlarım", 300);
            btnSonuclar.Click += (s, e) =>
            {
                new SonuclarForm(_aktifKullanici).ShowDialog();
            };

            // 5. Admin: Soru Bankası Yönetimi
            if (_aktifKullanici.Rol == "Admin")
            {
                Button btnSoruYonetimi = MenuButonuOlustur("⚙️  Soru Bankası Yönetimi", 350);
                btnSoruYonetimi.Click += (s, e) =>
                {
                    new SoruYonetimiForm().ShowDialog();
                    IstatistikleriYukle();
                };
                pnlSidebar.Controls.Add(btnSoruYonetimi);
            }

            // 6. Çıkış Yap
            Button btnCikis = MenuButonuOlustur("🚪  Çıkış Yap", 455);
            btnCikis.BackColor = Color.FromArgb(160, 45, 55);
            btnCikis.Click += (s, e) =>
            {
                this.Hide();
                new LoginForm().ShowDialog();
                this.Close();
            };

            pnlSidebar.Controls.Add(btnCikis);
            pnlSidebar.Controls.Add(btnSonuclar);
            pnlSidebar.Controls.Add(btnYanlislar);
            pnlSidebar.Controls.Add(btnMini);
            pnlSidebar.Controls.Add(btnSinavBasla);
            pnlSidebar.Controls.Add(pnlCizgi);
            pnlSidebar.Controls.Add(lblKullaniciBilgi);
            pnlSidebar.Controls.Add(lblLogo);

            // Sağ İçerik Alanı
            Label lblHosgeldin = new Label
            {
                Text = $"Hoş geldin, {_aktifKullanici.AdSoyad} 👋",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 45, 82),
                Location = new Point(265, 35),
                AutoSize = true
            };

            Label lblAltMetin = new Label
            {
                Text = "YDS hazırlık sürecinde güncel sistem durumun aşağıdadır.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 110, 125),
                Location = new Point(268, 72),
                AutoSize = true
            };

            // İstatistik Kartları
            Panel kart1 = IstatistikKartiOlustur("TOPLAM SORU", out lblSoruSayisi, new Point(265, 130), Color.FromArgb(41, 128, 185));
            Panel kart2 = IstatistikKartiOlustur("KATEGORİ SAYISI", out lblKategoriSayisi, new Point(475, 130), Color.FromArgb(39, 174, 96));
            Panel kart3 = IstatistikKartiOlustur("ÇÖZÜLEN SINAV", out lblSinavSayisi, new Point(685, 130), Color.FromArgb(142, 68, 173));

            this.Controls.Add(pnlSidebar);
            this.Controls.Add(lblHosgeldin);
            this.Controls.Add(lblAltMetin);
            this.Controls.Add(kart1);
            this.Controls.Add(kart2);
            this.Controls.Add(kart3);
        }

        private Button MenuButonuOlustur(string text, int y)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(15, y),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(38, 60, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Panel IstatistikKartiOlustur(string baslik, out Label lblDeger, Point konum, Color ustRenk)
        {
            Panel pnl = new Panel
            {
                Location = konum,
                Size = new Size(190, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel ustSerit = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = ustRenk
            };

            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(12, 22),
                AutoSize = true
            };

            lblDeger = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point(12, 48),
                AutoSize = true
            };

            pnl.Controls.Add(lblDeger);
            pnl.Controls.Add(lblBaslik);
            pnl.Controls.Add(ustSerit);
            return pnl;
        }

        private void IstatistikleriYukle()
        {
            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Sorular", conn))
                    lblSoruSayisi.Text = cmd.ExecuteScalar()?.ToString() ?? "0";

                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Kategoriler", conn))
                    lblKategoriSayisi.Text = cmd.ExecuteScalar()?.ToString() ?? "0";

                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Sinavlar WHERE KullaniciId = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _aktifKullanici.Id);
                    lblSinavSayisi.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                }
            }
        }
    }
}

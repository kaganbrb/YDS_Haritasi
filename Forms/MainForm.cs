using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        private readonly Color _renkSidebar = Color.FromArgb(15, 23, 42);
        private readonly Color _renkSidebarHover = Color.FromArgb(30, 41, 59);
        private readonly Color _renkAccent = Color.FromArgb(79, 70, 229);
        private readonly Color _renkAccentHover = Color.FromArgb(99, 102, 241);
        private readonly Color _renkBg = Color.FromArgb(241, 245, 249);
        private readonly Color _renkBaslik = Color.FromArgb(15, 23, 42);
        private readonly Color _renkAltMetin = Color.FromArgb(100, 116, 139);

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: Alt kontrollerde titremeyi azaltır
                return cp;
            }
        }

        public MainForm(Kullanici kullanici)
        {
            _aktifKullanici = kullanici;
            this.DoubleBuffered = true;
            InitializeComponent();
            IstatistikleriYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Çalışma Alanı";
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.Size = new Size(1020, 620);
            this.MinimumSize = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.BackColor = _renkBg;

            Panel pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 248,
                BackColor = _renkSidebar
            };

            Panel pnlBrand = new Panel { Dock = DockStyle.Top, Height = 85, BackColor = _renkSidebar };
            Panel pnlBrandDot = new Panel { Size = new Size(10, 26), Location = new Point(22, 30), BackColor = _renkAccent };
            YuvarlatBagla(pnlBrandDot, 5);

            Label lblLogo = new Label
            {
                Text = "YDS HARİTASI",
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 22),
                AutoSize = true
            };
            Label lblLogoAlt = new Label
            {
                Text = "SINAV & ANALİZ PLATFORMU",
                Font = new Font("Segoe UI", 7.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(42, 49),
                AutoSize = true
            };
            pnlBrand.Controls.AddRange(new Control[] { pnlBrandDot, lblLogo, lblLogoAlt });

            Panel pnlProfil = new Panel
            {
                Location = new Point(18, 92),
                Size = new Size(212, 54),
                BackColor = Color.FromArgb(30, 41, 59)
            };
            YuvarlatBagla(pnlProfil, 12);

            string basHarf = string.IsNullOrWhiteSpace(_aktifKullanici.AdSoyad)
                ? "U"
                : _aktifKullanici.AdSoyad.Substring(0, 1).ToUpper();

            Label lblAvatar = new Label
            {
                Text = basHarf,
                Size = new Size(34, 34),
                Location = new Point(10, 10),
                BackColor = _renkAccent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            YuvarlatBagla(lblAvatar, 17);

            Label lblAd = new Label
            {
                Text = _aktifKullanici.AdSoyad,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(52, 9),
                Size = new Size(150, 20),
                AutoEllipsis = true
            };
            Label lblRol = new Label
            {
                Text = _aktifKullanici.Rol == "Admin" ? "Yönetici Hesabı" : "Öğrenci Hesabı",
                Font = new Font("Segoe UI", 7.8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(52, 29),
                AutoSize = true
            };
            pnlProfil.Controls.AddRange(new Control[] { lblAvatar, lblAd, lblRol });

            Button btnSinavBasla = MenuButonuOlustur("Tam Deneme (80 Soru)", 172, true);
            btnSinavBasla.Click += (s, e) =>
            {
                new SinavForm(_aktifKullanici).ShowDialog();
                IstatistikleriYukle();
            };

            Button btnMini = MenuButonuOlustur("Kategori Mini Deneme", 224, false);
            btnMini.Click += (s, e) =>
            {
                var dlg = new Form
                {
                    Text = "Kategori Seç",
                    Size = new Size(320, 170),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.White
                };

                var lbl = new Label
                {
                    Text = "Çözmek istediğin kategoriyi seç:",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = _renkBaslik,
                    Location = new Point(22, 16),
                    AutoSize = true
                };
                var cmb = new ComboBox
                {
                    Location = new Point(22, 42),
                    Size = new Size(258, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9.5f)
                };
                cmb.Items.AddRange(new object[]
                {
                    "Vocabulary", "Grammar", "Cloze Test",
                    "Sentence Completion", "Translation", "Reading"
                });
                cmb.SelectedIndex = 0;

                var ok = new Button
                {
                    Text = "Denemeyi Başlat",
                    Location = new Point(22, 84),
                    Size = new Size(258, 36),
                    BackColor = _renkAccent,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    DialogResult = DialogResult.OK,
                    Cursor = Cursors.Hand
                };
                ok.FlatAppearance.BorderSize = 0;
                YuvarlatBagla(ok, 8);

                dlg.Controls.AddRange(new Control[] { lbl, cmb, ok });
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    new SinavForm(_aktifKullanici, kategoriFiltre: cmb.SelectedItem?.ToString()).ShowDialog();
                    IstatistikleriYukle();
                }
            };

            Button btnYanlislar = MenuButonuOlustur("Yanlışlarımı Çöz", 274, false);
            btnYanlislar.Click += (s, e) =>
            {
                new SinavForm(_aktifKullanici, sadeceYanlislar: true).ShowDialog();
                IstatistikleriYukle();
            };

            Button btnSonuclar = MenuButonuOlustur("Geçmiş Sonuçlarım", 324, false);
            btnSonuclar.Click += (s, e) => new SonuclarForm(_aktifKullanici).ShowDialog();

            if (_aktifKullanici.Rol == "Admin")
            {
                Button btnSoruYonetimi = MenuButonuOlustur("Soru Bankası Yönetimi", 374, false);
                btnSoruYonetimi.Click += (s, e) =>
                {
                    new SoruYonetimiForm().ShowDialog();
                    IstatistikleriYukle();
                };
                pnlSidebar.Controls.Add(btnSoruYonetimi);
            }

            Button btnCikis = new Button
            {
                Text = "Çıkış Yap",
                Location = new Point(18, pnlSidebar.Height - 62),
                Size = new Size(212, 40),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(45, 22, 32),
                ForeColor = Color.FromArgb(251, 113, 133),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btnCikis, 10);
            btnCikis.MouseEnter += (s, e) =>
            {
                btnCikis.BackColor = Color.FromArgb(190, 18, 60);
                btnCikis.ForeColor = Color.White;
            };
            btnCikis.MouseLeave += (s, e) =>
            {
                btnCikis.BackColor = Color.FromArgb(45, 22, 32);
                btnCikis.ForeColor = Color.FromArgb(251, 113, 133);
            };
            btnCikis.Click += (s, e) =>
            {
                PencereDurumunuKaydet();
                this.Hide();
                new LoginForm().ShowDialog();
                this.Close();
            };

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnCikis, btnSonuclar, btnYanlislar, btnMini, btnSinavBasla, pnlProfil, pnlBrand
            });

            TableLayoutPanel tlpIcerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkBg,
                Padding = new Padding(32, 28, 32, 28),
                ColumnCount = 1,
                RowCount = 3
            };
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 112f));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 182f));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlBaslik = new Panel { Dock = DockStyle.Fill, BackColor = _renkBg };
            Label lblEtiket = new Label
            {
                Text = "GENEL BAKIŞ",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = _renkAccent,
                Location = new Point(2, 4),
                AutoSize = true
            };
            Label lblHosgeldin = new Label
            {
                Text = $"Hoş geldin, {_aktifKullanici.AdSoyad}",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = _renkBaslik,
                Location = new Point(-2, 24),
                AutoSize = true
            };
            Label lblAltMetin = new Label
            {
                Text = "Soru bankası ve sınav performansının güncel özeti aşağıda yer alıyor.",
                Font = new Font("Segoe UI", 10),
                ForeColor = _renkAltMetin,
                Location = new Point(2, 66),
                AutoSize = true
            };
            pnlBaslik.Controls.AddRange(new Control[] { lblEtiket, lblHosgeldin, lblAltMetin });

            TableLayoutPanel tlpKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 4, 0, 18)
            };
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel kart1 = ModernKartOlustur("TOPLAM SORU", "Aktif soru havuzu", out lblSoruSayisi,
                Color.FromArgb(79, 70, 229), Color.FromArgb(238, 242, 255), new Padding(0, 0, 12, 0));
            Panel kart2 = ModernKartOlustur("KATEGORİ", "Farklı soru türü", out lblKategoriSayisi,
                Color.FromArgb(16, 185, 129), Color.FromArgb(236, 253, 245), new Padding(6, 0, 6, 0));
            Panel kart3 = ModernKartOlustur("ÇÖZÜLEN SINAV", "Tamamlanan oturum", out lblSinavSayisi,
                Color.FromArgb(245, 158, 11), Color.FromArgb(255, 251, 235), new Padding(12, 0, 0, 0));

            tlpKartlar.Controls.Add(kart1, 0, 0);
            tlpKartlar.Controls.Add(kart2, 1, 0);
            tlpKartlar.Controls.Add(kart3, 2, 0);

            Panel pnlBannerDis = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkBg,
                Padding = new Padding(0, 4, 0, 0)
            };

            Panel pnlBanner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 196,
                BackColor = Color.FromArgb(15, 23, 42)
            };
            YuvarlatBagla(pnlBanner, 16);

            TableLayoutPanel tlpBanner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(30, 24, 30, 24),
                BackColor = Color.Transparent
            };
            tlpBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210f));
            tlpBanner.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlBannerSol = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Label lblBannerTag = new Label
            {
                Text = "ÖNERİLEN ÇALIŞMA",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(129, 140, 248),
                Dock = DockStyle.Top,
                Height = 22
            };
            Label lblBannerBaslik = new Label
            {
                Text = "Gerçek YDS temposunda prova yap",
                Font = new Font("Segoe UI", 16.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40
            };
            Label lblBannerAciklama = new Label
            {
                Text = "80 soru ve 180 dakikalık geri sayım ile tam deneme başlat, Soru Haritası üzerinden sorular arasında hızlıca geçiş yap.",
                Font = new Font("Segoe UI", 9.6f),
                ForeColor = Color.FromArgb(203, 213, 225),
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 6, 18, 0)
            };
            pnlBannerSol.Controls.Add(lblBannerAciklama);
            pnlBannerSol.Controls.Add(lblBannerBaslik);
            pnlBannerSol.Controls.Add(lblBannerTag);

            Panel pnlBannerSag = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Button btnBannerBasla = new Button
            {
                Text = "Denemeyi Başlat  →",
                Size = new Size(190, 48),
                BackColor = _renkAccent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBannerBasla.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btnBannerBasla, 10);
            btnBannerBasla.MouseEnter += (s, e) => btnBannerBasla.BackColor = _renkAccentHover;
            btnBannerBasla.MouseLeave += (s, e) => btnBannerBasla.BackColor = _renkAccent;
            btnBannerBasla.Click += (s, e) =>
            {
                new SinavForm(_aktifKullanici).ShowDialog();
                IstatistikleriYukle();
            };

            pnlBannerSag.Controls.Add(btnBannerBasla);
            pnlBannerSag.Resize += (s, e) =>
            {
                btnBannerBasla.Location = new Point(
                    (pnlBannerSag.Width - btnBannerBasla.Width) / 2,
                    (pnlBannerSag.Height - btnBannerBasla.Height) / 2
                );
            };

            tlpBanner.Controls.Add(pnlBannerSol, 0, 0);
            tlpBanner.Controls.Add(pnlBannerSag, 1, 0);
            pnlBanner.Controls.Add(tlpBanner);
            pnlBannerDis.Controls.Add(pnlBanner);

            tlpIcerik.Controls.Add(pnlBaslik, 0, 0);
            tlpIcerik.Controls.Add(tlpKartlar, 0, 1);
            tlpIcerik.Controls.Add(pnlBannerDis, 0, 2);

            this.Controls.Add(tlpIcerik);
            this.Controls.Add(pnlSidebar);

            if (LoginForm.SonPencereBoyutu.HasValue && LoginForm.SonPencereDurumu == FormWindowState.Normal)
                this.Size = LoginForm.SonPencereBoyutu.Value;
            this.WindowState = LoginForm.SonPencereDurumu;

            this.FormClosing += (s, e) => PencereDurumunuKaydet();
        }

        private void PencereDurumunuKaydet()
        {
            if (this.WindowState != FormWindowState.Minimized)
                LoginForm.SonPencereDurumu = this.WindowState;
            if (this.WindowState == FormWindowState.Normal)
                LoginForm.SonPencereBoyutu = this.Size;
        }

        private Button MenuButonuOlustur(string text, int y, bool anaButon)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(18, y),
                Size = new Size(212, 42),
                BackColor = anaButon ? _renkAccent : _renkSidebar,
                ForeColor = anaButon ? Color.White : Color.FromArgb(203, 213, 225),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, anaButon ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btn, 10);

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = anaButon ? _renkAccentHover : _renkSidebarHover;
                btn.ForeColor = Color.White;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = anaButon ? _renkAccent : _renkSidebar;
                btn.ForeColor = anaButon ? Color.White : Color.FromArgb(203, 213, 225);
            };
            return btn;
        }

        private Panel ModernKartOlustur(string baslik, string altAciklama, out Label lblDeger, Color vurguRenk, Color vurguAcikBg, Padding margin)
        {
            Panel pnl = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                BackColor = Color.White
            };
            YuvarlatBagla(pnl, 16);

            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1.5f);
                using var path = YuvarlakYol(new Rectangle(1, 1, pnl.Width - 2, pnl.Height - 2), 16);
                e.Graphics.DrawPath(pen, path);
            };

            Panel rozet = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(34, 6),
                BackColor = vurguRenk
            };
            YuvarlatBagla(rozet, 3);

            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(20, 36),
                AutoSize = true
            };

            lblDeger = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(16, 56),
                AutoSize = true
            };

            Label lblAlt = new Label
            {
                Text = altAciklama,
                Font = new Font("Segoe UI", 8.3f),
                ForeColor = vurguRenk,
                BackColor = vurguAcikBg,
                Location = new Point(20, 116),
                Padding = new Padding(6, 2, 6, 2),
                AutoSize = true
            };
            lblAlt.Resize += (s, e) => Yuvarlat(lblAlt, 6);

            pnl.Controls.AddRange(new Control[] { rozet, lblBaslik, lblDeger, lblAlt });
            return pnl;
        }

        private void YuvarlatBagla(Control c, int yaricap)
        {
            Yuvarlat(c, yaricap);
            c.Resize += (s, e) =>
            {
                Yuvarlat(c, yaricap);
                c.Invalidate();
            };
        }

        private void Yuvarlat(Control c, int yaricap)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var path = YuvarlakYol(new Rectangle(0, 0, c.Width, c.Height), yaricap);
            var eski = c.Region;
            c.Region = new Region(path);
            eski?.Dispose();
        }

        private GraphicsPath YuvarlakYol(Rectangle rect, int yaricap)
        {
            var path = new GraphicsPath();
            int d = yaricap * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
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
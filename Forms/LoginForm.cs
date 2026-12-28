using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;
using YDS_Haritasi.Models;

namespace YDS_Haritasi.Forms
{
    public class LoginForm : Form
    {
        public static FormWindowState SonPencereDurumu = FormWindowState.Normal;
        public static Size? SonPencereBoyutu = null;

        private TextBox txtKullaniciAdi = null!;
        private TextBox txtSifre = null!;
        private Button btnGiris = null!;
        private Button btnKayitOl = null!;
        private Label lblDurum = null!;

        private readonly Color _renkKoyu = Color.FromArgb(15, 23, 42);
        private readonly Color _renkAccent = Color.FromArgb(79, 70, 229);
        private readonly Color _renkAccentHover = Color.FromArgb(99, 102, 241);
        private readonly Color _renkBg = Color.FromArgb(248, 250, 252);

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: Alt kontrollerde titremeyi azaltır
                return cp;
            }
        }

        public LoginForm()
        {
            this.DoubleBuffered = true;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Giriş";
            this.Size = new Size(860, 540);
            this.MinimumSize = new Size(760, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.BackColor = _renkBg;

            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // SOL PANEL: Marka & Tanıtım Alanı
            Panel pnlSol = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkKoyu,
                Margin = new Padding(0)
            };

            Panel pnlSolIcerik = new Panel
            {
                Size = new Size(320, 340),
                BackColor = Color.Transparent
            };

            Panel pnlCizgi = new Panel
            {
                Size = new Size(44, 6),
                Location = new Point(0, 12),
                BackColor = _renkAccent
            };
            YuvarlatBagla(pnlCizgi, 3);

            Label lblMarka = new Label
            {
                Text = "YDS HARİTASI",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(-3, 30),
                AutoSize = true
            };

            Label lblSlogan = new Label
            {
                Text = "Sınav hazırlığını ölçülebilir ve düzenli\nbir çalışma alanına taşı.",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(0, 78),
                Size = new Size(310, 48)
            };

            Label lblOzellik1 = OzellikSatiri("•  80 soruluk tam deneme ve 180 dk sayaç", 160);
            Label lblOzellik2 = OzellikSatiri("•  Kategori bazlı mini denemeler ve grafikler", 198);
            Label lblOzellik3 = OzellikSatiri("•  Yanlışlarını takip et, çözümleri incele", 236);

            pnlSolIcerik.Controls.AddRange(new Control[]
            {
                pnlCizgi, lblMarka, lblSlogan, lblOzellik1, lblOzellik2, lblOzellik3
            });

            pnlSol.Controls.Add(pnlSolIcerik);
            pnlSol.Resize += (s, e) =>
            {
                pnlSolIcerik.Location = new Point(
                    Math.Max(28, (pnlSol.Width - pnlSolIcerik.Width) / 2),
                    Math.Max(24, (pnlSol.Height - pnlSolIcerik.Height) / 2)
                );
            };

            // SAĞ PANEL: Modern Giriş Formu
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkBg,
                Margin = new Padding(0)
            };

            Panel pnlFormKart = new Panel
            {
                Size = new Size(350, 410),
                BackColor = Color.White
            };
            YuvarlatBagla(pnlFormKart, 18);
            pnlFormKart.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1.5f);
                using var path = YuvarlakYol(new Rectangle(1, 1, pnlFormKart.Width - 2, pnlFormKart.Height - 2), 18);
                e.Graphics.DrawPath(pen, path);
            };

            Label lblGirisBaslik = new Label
            {
                Text = "Tekrar hoş geldin",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = _renkKoyu,
                Location = new Point(32, 30),
                AutoSize = true
            };

            Label lblGirisAlt = new Label
            {
                Text = "Devam etmek için hesabına giriş yap.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(34, 66),
                AutoSize = true
            };

            Label lblKullanici = new Label
            {
                Text = "KULLANICI ADI",
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(34, 108),
                AutoSize = true
            };

            Panel pnlKadiKutu = InputKutusu(34, 128, 282, 40, out txtKullaniciAdi, false);

            Label lblSifre = new Label
            {
                Text = "ŞİFRE",
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(34, 182),
                AutoSize = true
            };

            Panel pnlSifreKutu = InputKutusu(34, 202, 282, 40, out txtSifre, true);

            btnGiris = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(34, 260),
                Size = new Size(282, 44),
                BackColor = _renkAccent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.2f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btnGiris, 10);
            btnGiris.MouseEnter += (s, e) => btnGiris.BackColor = _renkAccentHover;
            btnGiris.MouseLeave += (s, e) => btnGiris.BackColor = _renkAccent;
            btnGiris.Click += BtnGiris_Click;

            btnKayitOl = new Button
            {
                Text = "Yeni Öğrenci Hesabı Oluştur",
                Location = new Point(34, 314),
                Size = new Size(282, 38),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = _renkKoyu,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKayitOl.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btnKayitOl, 10);
            btnKayitOl.MouseEnter += (s, e) => btnKayitOl.BackColor = Color.FromArgb(226, 232, 240);
            btnKayitOl.MouseLeave += (s, e) => btnKayitOl.BackColor = Color.FromArgb(241, 245, 249);
            btnKayitOl.Click += BtnKayitOl_Click;

            lblDurum = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(20, 366),
                Size = new Size(310, 26),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlFormKart.Controls.AddRange(new Control[]
            {
                lblGirisBaslik, lblGirisAlt, lblKullanici, pnlKadiKutu,
                lblSifre, pnlSifreKutu, btnGiris, btnKayitOl, lblDurum
            });

            pnlSag.Controls.Add(pnlFormKart);
            pnlSag.Resize += (s, e) =>
            {
                pnlFormKart.Location = new Point(
                    Math.Max(16, (pnlSag.Width - pnlFormKart.Width) / 2),
                    Math.Max(16, (pnlSag.Height - pnlFormKart.Height) / 2)
                );
            };

            this.AcceptButton = btnGiris;
            tlpAna.Controls.Add(pnlSol, 0, 0);
            tlpAna.Controls.Add(pnlSag, 1, 0);
            this.Controls.Add(tlpAna);

            if (SonPencereBoyutu.HasValue && SonPencereDurumu == FormWindowState.Normal)
                this.Size = SonPencereBoyutu.Value;
            this.WindowState = SonPencereDurumu;

            this.FormClosing += (s, e) => PencereDurumunuKaydet();
        }

        private void PencereDurumunuKaydet()
        {
            if (this.WindowState != FormWindowState.Minimized)
                SonPencereDurumu = this.WindowState;
            if (this.WindowState == FormWindowState.Normal)
                SonPencereBoyutu = this.Size;
        }

        private Label OzellikSatiri(string text, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.6f),
                ForeColor = Color.FromArgb(226, 232, 240),
                Location = new Point(0, y),
                AutoSize = true
            };
        }

        private Panel InputKutusu(int x, int y, int w, int h, out TextBox tb, bool sifreMi)
        {
            Panel kutu = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            YuvarlatBagla(kutu, 9);
            kutu.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(203, 213, 225), 1.3f);
                using var path = YuvarlakYol(new Rectangle(0, 0, kutu.Width - 1, kutu.Height - 1), 9);
                e.Graphics.DrawPath(pen, path);
            };

            tb = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(248, 250, 252),
                Font = new Font("Segoe UI", 10.8f),
                ForeColor = _renkKoyu,
                Location = new Point(12, 10),
                Width = w - 24
            };
            if (sifreMi) tb.PasswordChar = '●';

            kutu.Controls.Add(tb);
            return kutu;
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

                            PencereDurumunuKaydet();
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
            using (var kayitForm = new KayitForm())
            {
                if (kayitForm.ShowDialog(this) == DialogResult.OK)
                {
                    txtKullaniciAdi.Text = kayitForm.KayitliKullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                    lblDurum.ForeColor = Color.ForestGreen;
                    lblDurum.Text = "Kayıt tamamlandı! Şifrenizi girip giriş yapın.";
                }
            }
        }
    }
}
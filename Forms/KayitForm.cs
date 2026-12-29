using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;

namespace YDS_Haritasi.Forms
{
    public class KayitForm : Form
    {
        public string KayitliKullaniciAdi { get; private set; } = "";

        private TextBox txtAdSoyad = null!;
        private TextBox txtKullaniciAdi = null!;
        private TextBox txtSifre = null!;
        private TextBox txtSifreTekrar = null!;
        private Button btnKayit = null!;
        private Button btnIptal = null!;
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

        public KayitForm()
        {
            this.DoubleBuffered = true;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Öğrenci Kaydı";
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.Size = new Size(860, 580);
            this.MinimumSize = new Size(760, 540);
            this.StartPosition = FormStartPosition.CenterParent;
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
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // SOL PANEL: Marka & Bilgi Alanı
            Panel pnlSol = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkKoyu,
                Margin = new Padding(0)
            };

            Panel pnlSolIcerik = new Panel
            {
                Size = new Size(310, 340),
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
                Text = "Yeni öğrenci hesabını oluştur ve\nkişisel çalışma alanına hemen başla.",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(0, 78),
                Size = new Size(300, 48)
            };

            Label lblOzellik1 = OzellikSatiri("•  Tüm sınav geçmişin hesabında saklanır", 160);
            Label lblOzellik2 = OzellikSatiri("•  Yanlışlarını tekrar çözme modunu açar", 198);
            Label lblOzellik3 = OzellikSatiri("•  Kategori bazlı ilerlemeni takip eder", 236);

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

            // SAĞ PANEL: Modern Kayıt Formu Kartı
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkBg,
                Margin = new Padding(0)
            };

            Panel pnlFormKart = new Panel
            {
                Size = new Size(370, 500),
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

            Label lblBaslik = new Label
            {
                Text = "Hesap oluştur",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = _renkKoyu,
                Location = new Point(32, 22),
                AutoSize = true
            };

            Label lblAlt = new Label
            {
                Text = "Öğrenci kaydı için aşağıdaki bilgileri doldur.",
                Font = new Font("Segoe UI", 9.3f),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(34, 56),
                AutoSize = true
            };

            Label lblAdSoyad = EtiketOlustur("AD SOYAD", 34, 92);
            Panel pnlAdSoyad = InputKutusu(34, 110, 302, 38, out txtAdSoyad, false);

            Label lblKadi = EtiketOlustur("KULLANICI ADI", 34, 158);
            Panel pnlKadi = InputKutusu(34, 176, 302, 38, out txtKullaniciAdi, false);

            Label lblSifre = EtiketOlustur("ŞİFRE", 34, 224);
            Panel pnlSifre = InputKutusu(34, 242, 302, 38, out txtSifre, true);

            Label lblSifreTekrar = EtiketOlustur("ŞİFRE TEKRAR", 34, 290);
            Panel pnlSifreTekrar = InputKutusu(34, 308, 302, 38, out txtSifreTekrar, true);

            btnKayit = new Button
            {
                Text = "Kaydı Tamamla",
                Location = new Point(34, 362),
                Size = new Size(302, 42),
                BackColor = _renkAccent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKayit.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btnKayit, 10);
            btnKayit.MouseEnter += (s, e) => btnKayit.BackColor = _renkAccentHover;
            btnKayit.MouseLeave += (s, e) => btnKayit.BackColor = _renkAccent;
            btnKayit.Click += BtnKayit_Click;

            btnIptal = new Button
            {
                Text = "Giriş Ekranına Dön",
                Location = new Point(34, 412),
                Size = new Size(302, 38),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = _renkKoyu,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btnIptal, 10);
            btnIptal.MouseEnter += (s, e) => btnIptal.BackColor = Color.FromArgb(226, 232, 240);
            btnIptal.MouseLeave += (s, e) => btnIptal.BackColor = Color.FromArgb(241, 245, 249);
            btnIptal.Click += (s, e) =>
            {
                PencereDurumunuKaydet();
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            lblDurum = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.Crimson,
                Location = new Point(20, 458),
                Size = new Size(330, 28),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlFormKart.Controls.AddRange(new Control[]
            {
                lblBaslik, lblAlt,
                lblAdSoyad, pnlAdSoyad,
                lblKadi, pnlKadi,
                lblSifre, pnlSifre,
                lblSifreTekrar, pnlSifreTekrar,
                btnKayit, btnIptal, lblDurum
            });

            pnlSag.Controls.Add(pnlFormKart);
            pnlSag.Resize += (s, e) =>
            {
                pnlFormKart.Location = new Point(
                    Math.Max(16, (pnlSag.Width - pnlFormKart.Width) / 2),
                    Math.Max(14, (pnlSag.Height - pnlFormKart.Height) / 2)
                );
            };

            this.AcceptButton = btnKayit;
            tlpAna.Controls.Add(pnlSol, 0, 0);
            tlpAna.Controls.Add(pnlSag, 1, 0);
            this.Controls.Add(tlpAna);

            // Önceki pencere boyutunu / tam ekran durumunu koru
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

        private Label EtiketOlustur(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(x, y),
                AutoSize = true
            };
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
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = _renkKoyu,
                Location = new Point(12, 9),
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

        private void BtnKayit_Click(object? sender, EventArgs e)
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

            if (sifre.Length < 4)
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Şifre en az 4 karakter olmalıdır.";
                return;
            }

            if (sifre != sifreTekrar)
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Şifreler birbiriyle eşleşmiyor.";
                return;
            }

            try
            {
                using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    using (var kontrolCmd = new SqliteCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kadi", conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@kadi", kadi);
                        long varMi = (long)(kontrolCmd.ExecuteScalar() ?? 0L);
                        if (varMi > 0)
                        {
                            lblDurum.ForeColor = Color.Crimson;
                            lblDurum.Text = "Bu kullanıcı adı zaten alınmış.";
                            return;
                        }
                    }

                    string insertSql = "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre, Rol) VALUES (@ad, @kadi, @sifre, 'Ogrenci')";
                    using (var cmd = new SqliteCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", adSoyad);
                        cmd.Parameters.AddWithValue("@kadi", kadi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.ExecuteNonQuery();
                    }
                }

                KayitliKullaniciAdi = kadi;
                PencereDurumunuKaydet();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblDurum.ForeColor = Color.Crimson;
                lblDurum.Text = "Kayıt sırasında hata oluştu: " + ex.Message;
            }
        }
    }
}
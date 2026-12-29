using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;

namespace YDS_Haritasi.Forms
{
    public class CozumIncelemeForm : Form
    {
        private readonly int _sinavId;
        private readonly List<(Panel kart, Label[] metinler)> _kartListesi = new();

        private FlowLayoutPanel flp = null!;
        private Label lblOzet = null!;

        // Modern Renk Paleti (Slate + Indigo)
        private readonly Color _renkKoyu = Color.FromArgb(15, 23, 42);         // #0F172A
        private readonly Color _renkAccent = Color.FromArgb(79, 70, 229);       // #4F46E5
        private readonly Color _renkBg = Color.FromArgb(241, 245, 249);         // #F1F5F9
        private readonly Color _renkYesil = Color.FromArgb(16, 185, 129);       // #10B981
        private readonly Color _renkYesilBg = Color.FromArgb(236, 253, 245);    // #ECFDF5
        private readonly Color _renkKirmizi = Color.FromArgb(225, 29, 72);      // #E11D48
        private readonly Color _renkKirmiziBg = Color.FromArgb(255, 241, 242);  // #FFF1F2
        private readonly Color _renkAltMetin = Color.FromArgb(100, 116, 139);   // #64748B
        private readonly Color _renkCerceve = Color.FromArgb(226, 232, 240);    // #E2E8F0

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: Alt kontrollerde titremeyi azaltır
                return cp;
            }
        }

        public CozumIncelemeForm(int sinavId)
        {
            _sinavId = sinavId;
            this.DoubleBuffered = true;
            InitializeComponent();
            CozumleriYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Detaylı Çözüm İnceleme";
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.Size = new Size(1020, 660);
            this.MinimumSize = new Size(820, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.BackColor = _renkBg;

            // ÜST BAR (Koyu Arduvaz)
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = _renkKoyu,
                Padding = new Padding(26, 0, 26, 0)
            };

            TableLayoutPanel tlpTop = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlTopSol = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel pnlDot = new Panel
            {
                Size = new Size(8, 28),
                Location = new Point(0, 20),
                BackColor = _renkAccent
            };
            YuvarlatBagla(pnlDot, 4);

            Label lblBaslik = new Label
            {
                Text = "Detaylı Çözüm İnceleme",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 12),
                AutoSize = true
            };
            Label lblAltBaslik = new Label
            {
                Text = "Sınav sonrası soru bazlı doğru, yanlış ve çözüm açıklamaları",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(20, 38),
                AutoSize = true
            };
            pnlTopSol.Controls.AddRange(new Control[] { pnlDot, lblBaslik, lblAltBaslik });

            Panel pnlTopSag = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel pnlOzetRozet = new Panel
            {
                Size = new Size(260, 36),
                BackColor = Color.FromArgb(30, 41, 59)
            };
            YuvarlatBagla(pnlOzetRozet, 10);

            lblOzet = new Label
            {
                Text = "Doğru: 0  •  Yanlış: 0  •  Boş: 0",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = Color.White
            };
            pnlOzetRozet.Controls.Add(lblOzet);
            pnlTopSag.Controls.Add(pnlOzetRozet);
            pnlTopSag.Resize += (s, e) =>
            {
                pnlOzetRozet.Location = new Point(
                    Math.Max(0, pnlTopSag.Width - pnlOzetRozet.Width),
                    (pnlTopSag.Height - pnlOzetRozet.Height) / 2
                );
            };

            tlpTop.Controls.Add(pnlTopSol, 0, 0);
            tlpTop.Controls.Add(pnlTopSag, 1, 0);
            pnlTop.Controls.Add(tlpTop);

            // KAYDIRILABİLİR KART ALANI
            flp = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(26, 20, 26, 22),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = _renkBg
            };
            flp.Resize += (s, e) => KartGenislikleriniGuncelle();

            this.Controls.Add(flp);
            this.Controls.Add(pnlTop);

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

        private void CozumleriYukle()
        {
            flp.Controls.Clear();
            _kartListesi.Clear();

            int dogruSayisi = 0, yanlisSayisi = 0, bosSayisi = 0;
            int baslangicGenislik = Math.Max(600, flp.ClientSize.Width - 60);

            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.SoruMetni, k.KategoriAdi, d.VerilenCevap, s.DogruCevap,
                           d.DogruMu, COALESCE(s.CozumAciklamasi, 'Açıklama bulunmuyor.')
                    FROM SinavDetaylari d
                    INNER JOIN Sorular s ON d.SoruId = s.Id
                    INNER JOIN Kategoriler k ON s.KategoriId = k.Id
                    WHERE d.SinavId = @sid";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", _sinavId);
                    using (var r = cmd.ExecuteReader())
                    {
                        int no = 1;
                        while (r.Read())
                        {
                            string soru = r.GetString(0);
                            string kat = r.GetString(1);
                            string hamVerilen = r.IsDBNull(2) ? "" : r.GetString(2);
                            bool bosMu = string.IsNullOrEmpty(hamVerilen);
                            string verilen = bosMu ? "BOŞ" : hamVerilen;
                            string dogru = r.GetString(3);
                            bool dogruMu = r.GetInt32(4) == 1;
                            string aciklama = r.GetString(5);

                            if (dogruMu) dogruSayisi++;
                            else if (bosMu) bosSayisi++;
                            else yanlisSayisi++;

                            Color durumRenk = dogruMu ? _renkYesil : _renkKirmizi;
                            Color durumBg = dogruMu ? _renkYesilBg : _renkKirmiziBg;
                            string durumYazi = dogruMu ? "DOĞRU" : (bosMu ? "BOŞ" : "YANLIŞ");

                            // Kart Konteyneri
                            Panel kart = new Panel
                            {
                                Width = baslangicGenislik,
                                AutoSize = true,
                                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                                MinimumSize = new Size(baslangicGenislik, 120),
                                BackColor = Color.White,
                                Margin = new Padding(0, 0, 0, 14),
                                Padding = new Padding(22, 16, 22, 16)
                            };

                            // Sol renkli şerit ve ince çerçeve
                            kart.Paint += (s, e) =>
                            {
                                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                                using var pen = new Pen(_renkCerceve, 1.4f);
                                using var path = YuvarlakYol(new Rectangle(0, 0, kart.Width - 1, kart.Height - 1), 12);
                                e.Graphics.DrawPath(pen, path);

                                using var seritBrush = new SolidBrush(durumRenk);
                                e.Graphics.FillRectangle(seritBrush, 0, 12, 5, Math.Max(0, kart.Height - 24));
                            };
                            kart.Resize += (s, e) => kart.Invalidate();

                            TableLayoutPanel tlpKart = new TableLayoutPanel
                            {
                                Dock = DockStyle.Top,
                                AutoSize = true,
                                ColumnCount = 1,
                                BackColor = Color.White
                            };
                            tlpKart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

                            // Üst Satır: Soru No + Kategori + Durum Rozeti
                            FlowLayoutPanel flpHeader = new FlowLayoutPanel
                            {
                                Dock = DockStyle.Top,
                                AutoSize = true,
                                WrapContents = true,
                                Margin = new Padding(0, 0, 0, 10),
                                BackColor = Color.White
                            };

                            Label lblNo = new Label
                            {
                                Text = $"Soru {no++}",
                                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                                ForeColor = _renkKoyu,
                                AutoSize = true,
                                Margin = new Padding(0, 3, 10, 0)
                            };

                            Label lblKat = new Label
                            {
                                Text = kat,
                                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                                ForeColor = _renkAccent,
                                BackColor = Color.FromArgb(238, 242, 255),
                                Padding = new Padding(8, 3, 8, 3),
                                AutoSize = true,
                                Margin = new Padding(0, 1, 8, 0)
                            };
                            lblKat.Resize += (s, e) => Yuvarlat(lblKat, 6);

                            Label lblDurum = new Label
                            {
                                Text = durumYazi,
                                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                                ForeColor = durumRenk,
                                BackColor = durumBg,
                                Padding = new Padding(8, 3, 8, 3),
                                AutoSize = true,
                                Margin = new Padding(0, 1, 0, 0)
                            };
                            lblDurum.Resize += (s, e) => Yuvarlat(lblDurum, 6);

                            flpHeader.Controls.AddRange(new Control[] { lblNo, lblKat, lblDurum });

                            // Soru Metni
                            Label lblSoru = new Label
                            {
                                Text = soru,
                                Font = new Font("Segoe UI", 9.8f),
                                ForeColor = _renkKoyu,
                                AutoSize = true,
                                MaximumSize = new Size(baslangicGenislik - 56, 0),
                                Margin = new Padding(0, 0, 0, 12)
                            };

                            // Cevap Karşılaştırma Satırı
                            Label lblCevaplar = new Label
                            {
                                Text = $"Senin Cevabın: {verilen}     |     Doğru Cevap: {dogru}",
                                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                                ForeColor = durumRenk,
                                AutoSize = true,
                                MaximumSize = new Size(baslangicGenislik - 56, 0),
                                Margin = new Padding(0, 0, 0, 10)
                            };

                            // Çözüm Açıklaması Kutusu
                            Panel pnlCozum = new Panel
                            {
                                Dock = DockStyle.Top,
                                AutoSize = true,
                                BackColor = Color.FromArgb(248, 250, 252),
                                Padding = new Padding(12, 9, 12, 9),
                                Margin = new Padding(0)
                            };
                            YuvarlatBagla(pnlCozum, 8);

                            Label lblCozum = new Label
                            {
                                Text = $"Çözüm: {aciklama}",
                                Font = new Font("Segoe UI", 9.1f),
                                ForeColor = _renkAltMetin,
                                AutoSize = true,
                                MaximumSize = new Size(baslangicGenislik - 82, 0)
                            };
                            pnlCozum.Controls.Add(lblCozum);

                            tlpKart.Controls.Add(flpHeader);
                            tlpKart.Controls.Add(lblSoru);
                            tlpKart.Controls.Add(lblCevaplar);
                            tlpKart.Controls.Add(pnlCozum);
                            kart.Controls.Add(tlpKart);

                            _kartListesi.Add((kart, new[] { lblSoru, lblCevaplar, lblCozum }));
                            flp.Controls.Add(kart);
                        }
                    }
                }
            }

            lblOzet.Text = $"Doğru: {dogruSayisi}  •  Yanlış: {yanlisSayisi}  •  Boş: {bosSayisi}";

            if (_kartListesi.Count == 0)
            {
                flp.Controls.Add(new Label
                {
                    Text = "Bu sınava ait inceleme kaydı bulunamadı.",
                    Font = new Font("Segoe UI", 10f, FontStyle.Italic),
                    ForeColor = _renkAltMetin,
                    AutoSize = true,
                    Margin = new Padding(4, 16, 0, 0)
                });
            }
            else
            {
                KartGenislikleriniGuncelle();
            }
        }

        private void KartGenislikleriniGuncelle()
        {
            int yeniGenislik = Math.Max(600, flp.ClientSize.Width - 58);
            flp.SuspendLayout();
            foreach (var (kart, metinler) in _kartListesi)
            {
                kart.Width = yeniGenislik;
                kart.MinimumSize = new Size(yeniGenislik, 120);
                if (metinler.Length >= 3)
                {
                    metinler[0].MaximumSize = new Size(yeniGenislik - 56, 0);
                    metinler[1].MaximumSize = new Size(yeniGenislik - 56, 0);
                    metinler[2].MaximumSize = new Size(yeniGenislik - 82, 0);
                }
            }
            flp.ResumeLayout();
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
    }
}
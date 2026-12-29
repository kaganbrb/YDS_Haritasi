using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;
using YDS_Haritasi.Models;

namespace YDS_Haritasi.Forms
{
    public class SinavForm : Form
    {
        private readonly Kullanici _aktifKullanici;
        private readonly string? _kategoriFiltre;
        private readonly bool _sadeceYanlislar;
        private readonly List<Soru> _sorular = new();
        private readonly Dictionary<int, string> _kullaniciCevaplari = new();
        private readonly List<Button> _haritaButonlari = new();
        private readonly List<Panel> _sikKartlari = new();
        private int _aktifIndex = 0;

        private System.Windows.Forms.Timer _timer = null!;
        private int _kalanSaniye;

        private Label lblSoruNo = null!, lblKategori = null!, lblSure = null!, lblSoruMetni = null!;
        private RadioButton rbA = null!, rbB = null!, rbC = null!, rbD = null!, rbE = null!;
        private Button btnOnceki = null!, btnSonraki = null!, btnBitir = null!;
        private FlowLayoutPanel flpHarita = null!;

        // Modern Renk Paleti (Slate + Indigo)
        private readonly Color _renkKoyu = Color.FromArgb(15, 23, 42);         // #0F172A
        private readonly Color _renkAccent = Color.FromArgb(79, 70, 229);       // #4F46E5
        private readonly Color _renkAccentHover = Color.FromArgb(99, 102, 241); // #6366F1
        private readonly Color _renkBg = Color.FromArgb(241, 245, 249);         // #F1F5F9
        private readonly Color _renkYesil = Color.FromArgb(16, 185, 129);       // #10B981
        private readonly Color _renkYesilHover = Color.FromArgb(5, 150, 105);   // #059669
        private readonly Color _renkAltMetin = Color.FromArgb(148, 163, 184);   // #94A3B8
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

        public SinavForm(Kullanici kullanici, string? kategoriFiltre = null, bool sadeceYanlislar = false)
        {
            _aktifKullanici = kullanici;
            _kategoriFiltre = kategoriFiltre;
            _sadeceYanlislar = sadeceYanlislar;
            this.DoubleBuffered = true;

            InitializeComponent();
            SorulariYukle();

            if (_sorular.Count == 0)
            {
                MessageBox.Show("Bu modda çözülecek soru bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Load += (s, e) => this.Close();
                return;
            }

            // Tam deneme 180 dk; mini deneme soru başına 2 dk
            _kalanSaniye = (_kategoriFiltre == null && !_sadeceYanlislar) ? 180 * 60 : _sorular.Count * 120;
            HaritayiOlustur();
            SoruGoster(_aktifIndex);
            TimerBaslat();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Sınav Ekranı";
            this.KeyPreview = true;
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.Size = new Size(1160, 680);
            this.MinimumSize = new Size(940, 600);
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
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75f));
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlTopSol = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel pnlDot = new Panel { Size = new Size(8, 28), Location = new Point(0, 20), BackColor = _renkAccent };
            YuvarlatBagla(pnlDot, 4);

            lblSoruNo = new Label
            {
                Text = "Soru 1 / 1",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 12),
                AutoSize = true
            };
            lblKategori = new Label
            {
                Text = "Kategori: -",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = _renkAltMetin,
                Location = new Point(20, 38),
                AutoSize = true
            };
            pnlTopSol.Controls.AddRange(new Control[] { pnlDot, lblSoruNo, lblKategori });

            Panel pnlTopSag = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel pnlSureRozet = new Panel
            {
                Size = new Size(148, 38),
                BackColor = Color.FromArgb(30, 41, 59)
            };
            YuvarlatBagla(pnlSureRozet, 10);

            lblSure = new Label
            {
                Text = "03:00:00",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(251, 191, 36)
            };
            pnlSureRozet.Controls.Add(lblSure);
            pnlTopSag.Controls.Add(pnlSureRozet);
            pnlTopSag.Resize += (s, e) =>
            {
                pnlSureRozet.Location = new Point(
                    Math.Max(0, pnlTopSag.Width - pnlSureRozet.Width),
                    (pnlTopSag.Height - pnlSureRozet.Height) / 2
                );
            };

            tlpTop.Controls.Add(pnlTopSol, 0, 0);
            tlpTop.Controls.Add(pnlTopSag, 1, 0);
            pnlTop.Controls.Add(tlpTop);

            // ALT AKSİYON BARI
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 76,
                BackColor = Color.White,
                Padding = new Padding(26, 14, 26, 14)
            };
            pnlAlt.Paint += (s, e) =>
            {
                using var pen = new Pen(_renkCerceve, 1f);
                e.Graphics.DrawLine(pen, 0, 0, pnlAlt.Width, 0);
            };

            TableLayoutPanel tlpAlt = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tlpAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165f));
            tlpAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275f));
            tlpAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            btnOnceki = ModernButon("←  Önceki", Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), _renkKoyu, 150, 44);
            btnOnceki.Click += (s, e) => { CevabiKaydet(); if (_aktifIndex > 0) { _aktifIndex--; SoruGoster(_aktifIndex); } };

            Panel pnlOrtaBtn = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            btnSonraki = ModernButon("Sonraki  →", _renkAccent, _renkAccentHover, Color.White, 150, 44);
            btnSonraki.Location = new Point(4, 2);
            btnSonraki.Click += (s, e) => { CevabiKaydet(); if (_aktifIndex < _sorular.Count - 1) { _aktifIndex++; SoruGoster(_aktifIndex); } };
            pnlOrtaBtn.Controls.Add(btnSonraki);

            btnBitir = ModernButon("Sınavı Bitir ve Çözümleri Gör", _renkYesil, _renkYesilHover, Color.White, 270, 44);
            btnBitir.Anchor = AnchorStyles.Right;
            btnBitir.Click += (s, e) => SinaviBitir();

            tlpAlt.Controls.Add(btnOnceki, 0, 0);
            tlpAlt.Controls.Add(pnlOrtaBtn, 1, 0);
            tlpAlt.Controls.Add(btnBitir, 2, 0);
            pnlAlt.Controls.Add(tlpAlt);

            // ORTA ANA ALAN (Sol: Soru + Şıklar | Sağ: Soru Haritası)
            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(26, 20, 26, 18),
                BackColor = _renkBg
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 278f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Sol Sütun: Soru Kartı + Şıklar Kartı
            TableLayoutPanel tlpSol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 18, 0),
                BackColor = Color.Transparent
            };
            tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));

            // Soru Metni Kartı
            Panel pnlSoru = KartPanelOlustur(new Padding(0, 0, 0, 14), new Padding(22));
            Label lblSoruEtiket = new Label
            {
                Text = "SORU METNİ",
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = _renkAccent,
                Dock = DockStyle.Top,
                Height = 22
            };
            Panel pnlSoruScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
            lblSoruMetni = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Font = new Font("Segoe UI", 11f),
                ForeColor = _renkKoyu,
                BackColor = Color.White,
                Padding = new Padding(0, 4, 8, 8)
            };
            pnlSoruScroll.Resize += (s, e) =>
            {
                lblSoruMetni.MaximumSize = new Size(Math.Max(200, pnlSoruScroll.ClientSize.Width - 10), 0);
            };
            pnlSoruScroll.Controls.Add(lblSoruMetni);
            pnlSoru.Controls.Add(pnlSoruScroll);
            pnlSoru.Controls.Add(lblSoruEtiket);

            // Şıklar Alanı
            Panel pnlSiklar = KartPanelOlustur(new Padding(0), new Padding(18, 12, 18, 12));
            TableLayoutPanel tlpSiklar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.White
            };
            tlpSiklar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            for (int i = 0; i < 5; i++)
                tlpSiklar.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

            rbA = SikOlustur(tlpSiklar, 0);
            rbB = SikOlustur(tlpSiklar, 1);
            rbC = SikOlustur(tlpSiklar, 2);
            rbD = SikOlustur(tlpSiklar, 3);
            rbE = SikOlustur(tlpSiklar, 4);

            pnlSiklar.Controls.Add(tlpSiklar);
            tlpSol.Controls.Add(pnlSoru, 0, 0);
            tlpSol.Controls.Add(pnlSiklar, 0, 1);

            // Sağ Sütun: Soru Haritası (Optik Form)
            Panel pnlHaritaWrap = KartPanelOlustur(new Padding(0), new Padding(1));
            Panel pnlHaritaBaslik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = _renkKoyu
            };
            Label lblHaritaBaslik = new Label
            {
                Text = "SORU HARİTASI",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            pnlHaritaBaslik.Controls.Add(lblHaritaBaslik);

            Panel pnlLejant = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 34,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 0, 10, 0)
            };
            Label lblLejant = new Label
            {
                Text = "Aktif: Lacivert  •  Cevaplandı: Yeşil",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 7.8f),
                ForeColor = Color.FromArgb(100, 116, 139)
            };
            pnlLejant.Controls.Add(lblLejant);

            flpHarita = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10, 10, 6, 10),
                BackColor = Color.White
            };

            pnlHaritaWrap.Controls.Add(flpHarita);
            pnlHaritaWrap.Controls.Add(pnlLejant);
            pnlHaritaWrap.Controls.Add(pnlHaritaBaslik);

            tlpAna.Controls.Add(tlpSol, 0, 0);
            tlpAna.Controls.Add(pnlHaritaWrap, 1, 0);

            this.Controls.Add(tlpAna);
            this.Controls.Add(pnlAlt);
            this.Controls.Add(pnlTop);

            // Önceki pencere boyutunu / tam ekran durumunu koru
            if (LoginForm.SonPencereBoyutu.HasValue && LoginForm.SonPencereDurumu == FormWindowState.Normal)
                this.Size = LoginForm.SonPencereBoyutu.Value;
            this.WindowState = LoginForm.SonPencereDurumu;

            this.FormClosing += (s, e) =>
            {
                _timer?.Stop();
                PencereDurumunuKaydet();
            };
        }

        private void PencereDurumunuKaydet()
        {
            if (this.WindowState != FormWindowState.Minimized)
                LoginForm.SonPencereDurumu = this.WindowState;
            if (this.WindowState == FormWindowState.Normal)
                LoginForm.SonPencereBoyutu = this.Size;
        }

        private Panel KartPanelOlustur(Padding margin, Padding padding)
        {
            Panel pnl = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                Padding = padding,
                BackColor = Color.White
            };
            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(_renkCerceve, 1.4f);
                using var path = YuvarlakYol(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
                e.Graphics.DrawPath(pen, path);
            };
            pnl.Resize += (s, e) => pnl.Invalidate();
            return pnl;
        }

        private Button ModernButon(string text, Color normalBg, Color hoverBg, Color foreColor, int w, int h)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(w, h),
                BackColor = normalBg,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btn, 10);
            btn.MouseEnter += (s, e) => { if (btn.Enabled) btn.BackColor = hoverBg; };
            btn.MouseLeave += (s, e) => { if (btn.Enabled) btn.BackColor = normalBg; };
            return btn;
        }

        private RadioButton SikOlustur(TableLayoutPanel tlp, int satir)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 4),
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            YuvarlatBagla(kart, 9);

            var rb = new RadioButton
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f),
                ForeColor = _renkKoyu,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            rb.CheckedChanged += (s, e) =>
            {
                kart.BackColor = rb.Checked
                    ? Color.FromArgb(238, 242, 255)
                    : Color.FromArgb(248, 250, 252);
                kart.Invalidate();

                if (rb.Checked)
                {
                    CevabiKaydet();
                    HaritaRenkGuncelle();
                }
            };

            kart.Controls.Add(rb);
            _sikKartlari.Add(kart);
            tlp.Controls.Add(kart, 0, satir);
            return rb;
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

        private void HaritayiOlustur()
        {
            flpHarita.Controls.Clear();
            _haritaButonlari.Clear();
            for (int i = 0; i < _sorular.Count; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = (i + 1).ToString(),
                    Size = new Size(38, 32),
                    Margin = new Padding(3),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = _renkKoyu,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                YuvarlatBagla(btn, 7);
                btn.Click += (s, e) => { CevabiKaydet(); _aktifIndex = idx; SoruGoster(_aktifIndex); };
                _haritaButonlari.Add(btn);
                flpHarita.Controls.Add(btn);
            }
        }

        private void HaritaRenkGuncelle()
        {
            for (int i = 0; i < _haritaButonlari.Count; i++)
            {
                var btn = _haritaButonlari[i];
                if (i == _aktifIndex)
                {
                    btn.BackColor = _renkAccent;
                    btn.ForeColor = Color.White;
                }
                else if (_kullaniciCevaplari.ContainsKey(_sorular[i].Id))
                {
                    btn.BackColor = _renkYesil;
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(241, 245, 249);
                    btn.ForeColor = _renkKoyu;
                }
            }
        }

        private void SorulariYukle()
        {
            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"SELECT s.Id, k.KategoriAdi, s.SoruMetni, s.SecenekA, s.SecenekB, s.SecenekC, s.SecenekD, s.SecenekE, s.DogruCevap, COALESCE(s.CozumAciklamasi, ''), s.ZorlukSeviyesi
                               FROM Sorular s INNER JOIN Kategoriler k ON s.KategoriId = k.Id ";

                if (_sadeceYanlislar)
                    sql += "INNER JOIN YanlisSorular y ON s.Id = y.SoruId WHERE y.KullaniciId = @uid ";
                else if (!string.IsNullOrEmpty(_kategoriFiltre))
                    sql += "WHERE k.KategoriAdi = @kat ";

                sql += "ORDER BY s.Id";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (_sadeceYanlislar) cmd.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
                    else if (!string.IsNullOrEmpty(_kategoriFiltre)) cmd.Parameters.AddWithValue("@kat", _kategoriFiltre);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            _sorular.Add(new Soru
                            {
                                Id = r.GetInt32(0), KategoriAdi = r.GetString(1), SoruMetni = r.GetString(2),
                                SecenekA = r.GetString(3), SecenekB = r.GetString(4), SecenekC = r.GetString(5),
                                SecenekD = r.GetString(6), SecenekE = r.GetString(7), DogruCevap = r.GetString(8),
                                CozumAciklamasi = r.GetString(9), ZorlukSeviyesi = r.GetString(10)
                            });
                        }
                    }
                }
            }
        }

        private void SoruGoster(int index)
        {
            var s = _sorular[index];
            lblSoruNo.Text = $"Soru {index + 1} / {_sorular.Count}";
            lblKategori.Text = $"Kategori: {s.KategoriAdi}  •  Seviye: {s.ZorlukSeviyesi}";
            lblSoruMetni.Text = s.SoruMetni;

            rbA.Text = $"A)  {s.SecenekA}";
            rbB.Text = $"B)  {s.SecenekB}";
            rbC.Text = $"C)  {s.SecenekC}";
            rbD.Text = $"D)  {s.SecenekD}";
            rbE.Text = $"E)  {s.SecenekE}";

            rbA.Checked = rbB.Checked = rbC.Checked = rbD.Checked = rbE.Checked = false;
            if (_kullaniciCevaplari.TryGetValue(s.Id, out string? secim))
            {
                if (secim == "A") rbA.Checked = true;
                else if (secim == "B") rbB.Checked = true;
                else if (secim == "C") rbC.Checked = true;
                else if (secim == "D") rbD.Checked = true;
                else if (secim == "E") rbE.Checked = true;
            }

            btnOnceki.Enabled = index > 0;
            btnSonraki.Enabled = index < _sorular.Count - 1;
            HaritaRenkGuncelle();
        }

        private void CevabiKaydet()
        {
            var s = _sorular[_aktifIndex];
            if (rbA.Checked) _kullaniciCevaplari[s.Id] = "A";
            else if (rbB.Checked) _kullaniciCevaplari[s.Id] = "B";
            else if (rbC.Checked) _kullaniciCevaplari[s.Id] = "C";
            else if (rbD.Checked) _kullaniciCevaplari[s.Id] = "D";
            else if (rbE.Checked) _kullaniciCevaplari[s.Id] = "E";
        }

        private void TimerBaslat()
        {
            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (s, e) =>
            {
                _kalanSaniye--;
                var ts = TimeSpan.FromSeconds(Math.Max(0, _kalanSaniye));
                lblSure.Text = $"{ts:hh\\:mm\\:ss}";
                if (_kalanSaniye <= 0) { _timer.Stop(); SinaviBitir(); }
            };
            _timer.Start();
        }

        private void SinaviBitir()
        {
            _timer?.Stop();
            CevabiKaydet();

            int dogru = 0, yanlis = 0, bos = 0;
            foreach (var s in _sorular)
            {
                if (!_kullaniciCevaplari.TryGetValue(s.Id, out string? c)) bos++;
                else if (c == s.DogruCevap) dogru++;
                else yanlis++;
            }

            double puan = Math.Round((double)dogru / _sorular.Count * 100.0, 2);
            int sinavId = 0;

            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("INSERT INTO Sinavlar (KullaniciId, Tarih, ToplamSoru, DogruSayisi, YanlisSayisi, Puan) VALUES (@uid, @t, @top, @d, @y, @p); SELECT last_insert_rowid();", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
                    cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    cmd.Parameters.AddWithValue("@top", _sorular.Count);
                    cmd.Parameters.AddWithValue("@d", dogru);
                    cmd.Parameters.AddWithValue("@y", yanlis);
                    cmd.Parameters.AddWithValue("@p", puan);
                    sinavId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (var s in _sorular)
                {
                    _kullaniciCevaplari.TryGetValue(s.Id, out string? verilen);
                    bool dogruMu = verilen == s.DogruCevap;

                    using (var cmdDet = new SqliteCommand("INSERT INTO SinavDetaylari (SinavId, SoruId, VerilenCevap, DogruMu) VALUES (@sid, @qid, @vc, @dm)", conn))
                    {
                        cmdDet.Parameters.AddWithValue("@sid", sinavId);
                        cmdDet.Parameters.AddWithValue("@qid", s.Id);
                        cmdDet.Parameters.AddWithValue("@vc", verilen ?? "");
                        cmdDet.Parameters.AddWithValue("@dm", dogruMu ? 1 : 0);
                        cmdDet.ExecuteNonQuery();
                    }

                    if (dogruMu)
                    {
                        using var cmdDel = new SqliteCommand("DELETE FROM YanlisSorular WHERE KullaniciId = @uid AND SoruId = @qid", conn);
                        cmdDel.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
                        cmdDel.Parameters.AddWithValue("@qid", s.Id);
                        cmdDel.ExecuteNonQuery();
                    }
                    else if (!string.IsNullOrEmpty(verilen))
                    {
                        using var cmdIns = new SqliteCommand("INSERT OR IGNORE INTO YanlisSorular (KullaniciId, SoruId) VALUES (@uid, @qid)", conn);
                        cmdIns.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
                        cmdIns.Parameters.AddWithValue("@qid", s.Id);
                        cmdIns.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show($"Sınav Tamamlandı!\n\nDoğru: {dogru} | Yanlış: {yanlis} | Boş: {bos}\nYDS Puanınız: {puan} / 100", "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PencereDurumunuKaydet();
            new CozumIncelemeForm(sinavId).ShowDialog();
            this.Close();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
{
    switch (keyData)
    {
        case Keys.A: rbA.Checked = true; return true;
        case Keys.B: rbB.Checked = true; return true;
        case Keys.C: rbC.Checked = true; return true;
        case Keys.D: rbD.Checked = true; return true;
        case Keys.E: rbE.Checked = true; return true;

        case Keys.Left:
            if (btnOnceki.Enabled) btnOnceki.PerformClick();
            return true;

        case Keys.Right:
            if (btnSonraki.Enabled) btnSonraki.PerformClick();
            return true;
    }

    return base.ProcessCmdKey(ref msg, keyData);
}

    }
}
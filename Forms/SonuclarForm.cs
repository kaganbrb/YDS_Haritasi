using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;
using YDS_Haritasi.Models;

namespace YDS_Haritasi.Forms
{
    public class SonuclarForm : Form
    {
        private readonly Kullanici _aktifKullanici;
        private DataGridView dgvSonuclar = null!;
        private TableLayoutPanel tlpGrafik = null!;

        // Modern Renk Paleti (Slate + Indigo)
        private readonly Color _renkKoyu = Color.FromArgb(15, 23, 42);         // #0F172A
        private readonly Color _renkAccent = Color.FromArgb(79, 70, 229);       // #4F46E5
        private readonly Color _renkBg = Color.FromArgb(241, 245, 249);         // #F1F5F9
        private readonly Color _renkYesil = Color.FromArgb(16, 185, 129);       // #10B981
        private readonly Color _renkAmber = Color.FromArgb(245, 158, 11);       // #F59E0B
        private readonly Color _renkKirmizi = Color.FromArgb(239, 68, 68);      // #EF4444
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

        public SonuclarForm(Kullanici kullanici)
        {
            _aktifKullanici = kullanici;
            this.DoubleBuffered = true;
            InitializeComponent();
            SonuclariYukle();
            KategoriGrafikYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Sonuçlar ve Başarı Analizi";
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.Size = new Size(1020, 660);
            this.MinimumSize = new Size(860, 560);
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

            Panel pnlDot = new Panel
            {
                Size = new Size(8, 28),
                Location = new Point(26, 20),
                BackColor = _renkAccent
            };
            YuvarlatBagla(pnlDot, 4);

            Label lblBaslik = new Label
            {
                Text = "Geçmiş Sonuçlar ve Başarı Analizi",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(44, 12),
                AutoSize = true
            };
            Label lblAltBaslik = new Label
            {
                Text = $"{_aktifKullanici.AdSoyad}  •  Tamamlanan sınavlar ve kategori performans özeti",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(46, 38),
                AutoSize = true
            };
            pnlTop.Controls.AddRange(new Control[] { pnlDot, lblBaslik, lblAltBaslik });

            // ANA ESNEK YERLEŞİM
            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(26, 20, 26, 22),
                BackColor = _renkBg
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 54f)); // Sınavlar Tablosu
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 46f)); // Kategori Grafiği

            // ÜST KART: Sınav Geçmişi Tablosu
            Panel pnlTabloKart = KartPanelOlustur(new Padding(0, 0, 0, 14), new Padding(18, 14, 18, 14));

            Panel pnlTabloUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.White
            };
            Label lblTabloBaslik = new Label
            {
                Text = "SINAV GEÇMİŞİ",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = _renkAccent,
                Location = new Point(2, 6),
                AutoSize = true
            };
            Label lblIpucu = new Label
            {
                Text = "Çözümleri incelemek için bir sınava çift tıklayın",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = _renkAltMetin,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                AutoSize = true
            };
            pnlTabloUst.Controls.AddRange(new Control[] { lblTabloBaslik, lblIpucu });
            pnlTabloUst.Resize += (s, e) =>
            {
                lblIpucu.Location = new Point(Math.Max(140, pnlTabloUst.Width - lblIpucu.Width - 2), 6);
            };

            dgvSonuclar = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = _renkCerceve,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };

            dgvSonuclar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSonuclar.ColumnHeadersHeight = 40;
            dgvSonuclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSonuclar.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _renkKoyu,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Padding = new Padding(10, 0, 0, 0),
                SelectionBackColor = _renkKoyu,
                SelectionForeColor = Color.White
            };

            dgvSonuclar.RowTemplate.Height = 38;
            dgvSonuclar.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = _renkKoyu,
                Font = new Font("Segoe UI", 9.5f),
                SelectionBackColor = Color.FromArgb(238, 242, 255),
                SelectionForeColor = _renkKoyu,
                Padding = new Padding(10, 0, 0, 0)
            };
            dgvSonuclar.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = _renkKoyu,
                SelectionBackColor = Color.FromArgb(238, 242, 255),
                SelectionForeColor = _renkKoyu,
                Padding = new Padding(10, 0, 0, 0)
            };

            dgvSonuclar.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvSonuclar.Rows[e.RowIndex].Cells["Id"].Value != null)
                {
                    int sid = Convert.ToInt32(dgvSonuclar.Rows[e.RowIndex].Cells["Id"].Value);
                    PencereDurumunuKaydet();
                    new CozumIncelemeForm(sid).ShowDialog();
                }
            };

            pnlTabloKart.Controls.Add(dgvSonuclar);
            pnlTabloKart.Controls.Add(pnlTabloUst);

            // ALT KART: Kategori Bazlı Başarı Yüzdeleri
            Panel pnlGrafikKart = KartPanelOlustur(new Padding(0), new Padding(18, 14, 18, 14));

            Label lblGrafikBaslik = new Label
            {
                Text = "KATEGORİ BAZLI BAŞARI YÜZDELERİ",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = _renkAccent
            };

            Panel pnlGrafikScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(0, 6, 8, 4)
            };

            tlpGrafik = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                BackColor = Color.White
            };
            tlpGrafik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            pnlGrafikScroll.Controls.Add(tlpGrafik);
            pnlGrafikKart.Controls.Add(pnlGrafikScroll);
            pnlGrafikKart.Controls.Add(lblGrafikBaslik);

            tlpAna.Controls.Add(pnlTabloKart, 0, 0);
            tlpAna.Controls.Add(pnlGrafikKart, 0, 1);

            this.Controls.Add(tlpAna);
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

        private void SonuclariYukle()
        {
            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();
            string sql = "SELECT Id, Tarih AS 'Tarih', ToplamSoru AS 'Soru', DogruSayisi AS 'Doğru', YanlisSayisi AS 'Yanlış', Puan AS 'Puan' FROM Sinavlar WHERE KullaniciId = @uid ORDER BY Id DESC";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
            using var r = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(r);
            dgvSonuclar.DataSource = dt;
            if (dgvSonuclar.Columns.Contains("Id"))
                dgvSonuclar.Columns["Id"]!.Visible = false;
        }

        private void KategoriGrafikYukle()
        {
            tlpGrafik.Controls.Clear();
            tlpGrafik.RowCount = 0;

            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();
            string sql = @"
                SELECT k.KategoriAdi, COUNT(d.Id) AS Toplam, SUM(d.DogruMu) AS Dogru
                FROM SinavDetaylari d
                INNER JOIN Sinavlar sv ON d.SinavId = sv.Id
                INNER JOIN Sorular s ON d.SoruId = s.Id
                INNER JOIN Kategoriler k ON s.KategoriId = k.Id
                WHERE sv.KullaniciId = @uid
                GROUP BY k.KategoriAdi";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
            using var r = cmd.ExecuteReader();

            bool veriVar = false;
            while (r.Read())
            {
                veriVar = true;
                string kat = r.GetString(0);
                int top = r.GetInt32(1);
                int dog = r.IsDBNull(2) ? 0 : r.GetInt32(2);
                int yuzde = top > 0 ? (int)Math.Round(dog * 100.0 / top) : 0;

                Color barRenk = yuzde >= 70 ? _renkYesil : (yuzde >= 45 ? _renkAmber : _renkKirmizi);

                TableLayoutPanel row = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 32,
                    ColumnCount = 3,
                    RowCount = 1,
                    Margin = new Padding(0, 2, 0, 6),
                    BackColor = Color.White
                };
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185f));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95f));

                Label lblKat = new Label
                {
                    Text = kat,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                    ForeColor = _renkKoyu
                };

                Panel pnlBarBg = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4, 9, 10, 9),
                    BackColor = Color.FromArgb(241, 245, 249)
                };
                YuvarlatBagla(pnlBarBg, 6);

                pnlBarBg.Paint += (s, e) =>
                {
                    if (yuzde <= 0 || pnlBarBg.Width <= 0) return;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    int dolulukW = Math.Max(8, (int)Math.Round(pnlBarBg.Width * (yuzde / 100.0)));
                    using var brush = new SolidBrush(barRenk);
                    using var path = YuvarlakYol(new Rectangle(0, 0, dolulukW, pnlBarBg.Height), 6);
                    e.Graphics.FillPath(brush, path);
                };

                Label lblOran = new Label
                {
                    Text = $"%{yuzde} ({dog}/{top})",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = barRenk
                };

                row.Controls.Add(lblKat, 0, 0);
                row.Controls.Add(pnlBarBg, 1, 0);
                row.Controls.Add(lblOran, 2, 0);

                int rIdx = tlpGrafik.RowCount++;
                tlpGrafik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlpGrafik.Controls.Add(row, 0, rIdx);
            }

            if (!veriVar)
            {
                Label lblBos = new Label
                {
                    Text = "Henüz tamamlanmış bir sınav bulunmuyor.",
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                    ForeColor = _renkAltMetin,
                    AutoSize = true,
                    Margin = new Padding(4, 12, 0, 0)
                };
                tlpGrafik.RowCount = 1;
                tlpGrafik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlpGrafik.Controls.Add(lblBos, 0, 0);
            }
        }
    }
}
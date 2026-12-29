using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;

namespace YDS_Haritasi.Forms
{
    public class SoruYonetimiForm : Form
    {
        private ComboBox cmbKategori = null!;
        private ComboBox cmbZorluk = null!;
        private ComboBox cmbDogru = null!;
        private TextBox txtSoru = null!;
        private TextBox txtA = null!, txtB = null!, txtC = null!, txtD = null!, txtE = null!;
        private TextBox txtAciklama = null!;

        private TextBox txtArama = null!;
        private ComboBox cmbFiltreKategori = null!;
        private ComboBox cmbFiltreZorluk = null!;
        private DataGridView dgvSorular = null!;

        private int? _seciliSoruId = null;

        // Modern Renk Paleti (Slate + Indigo)
        private readonly Color _renkKoyu = Color.FromArgb(15, 23, 42);         // #0F172A
        private readonly Color _renkAccent = Color.FromArgb(79, 70, 229);       // #4F46E5
        private readonly Color _renkAccentHover = Color.FromArgb(99, 102, 241); // #6366F1
        private readonly Color _renkBg = Color.FromArgb(241, 245, 249);         // #F1F5F9
        private readonly Color _renkYesil = Color.FromArgb(16, 185, 129);       // #10B981
        private readonly Color _renkYesilHover = Color.FromArgb(5, 150, 105);   // #059669
        private readonly Color _renkKirmizi = Color.FromArgb(225, 29, 72);      // #E11D48
        private readonly Color _renkKirmiziHover = Color.FromArgb(190, 18, 60); // #BE123C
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

        public SoruYonetimiForm()
        {
            this.DoubleBuffered = true;
            InitializeComponent();
            KategorileriYukle();
            SorulariListele();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI — Soru Bankası Yönetimi";
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.Size = new Size(1180, 700);
            this.MinimumSize = new Size(1020, 640);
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
                Text = "Soru Bankası Yönetimi",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(44, 12),
                AutoSize = true
            };
            Label lblAltBaslik = new Label
            {
                Text = "Yönetici Paneli  •  Soru ekleme, güncelleme, arama, filtreleme ve silme",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(46, 38),
                AutoSize = true
            };
            pnlTop.Controls.AddRange(new Control[] { pnlDot, lblBaslik, lblAltBaslik });

            // ANA ESNEK YERLEŞİM (Sol: Form Kartı | Sağ: Filtre + Tablo + Sil)
            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(22, 18, 22, 18),
                BackColor = _renkBg
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 456f));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // ── SOL PANEL: Soru Ekleme / Güncelleme Formu ──
            Panel pnlSol = KartPanelOlustur(new Padding(0, 0, 14, 0), new Padding(18, 14, 18, 14));

            Label lblSolBaslik = new Label
            {
                Text = "SORU DETAYLARI",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = _renkAccent,
                Dock = DockStyle.Top,
                Height = 24
            };

            // Alt Butonlar
            TableLayoutPanel tlpSolBtn = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 0),
                BackColor = Color.White
            };
            tlpSolBtn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpSolBtn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpSolBtn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            Button btnEkle = ModernButon("Yeni Ekle", _renkYesil, _renkYesilHover, Color.White, new Padding(0, 0, 4, 0));
            btnEkle.Click += BtnEkle_Click;

            Button btnGuncelle = ModernButon("Güncelle", _renkAccent, _renkAccentHover, Color.White, new Padding(2, 0, 2, 0));
            btnGuncelle.Click += BtnGuncelle_Click;

            Button btnTemizle = ModernButon("Temizle", Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), _renkKoyu, new Padding(4, 0, 0, 0));
            btnTemizle.Click += (s, e) => FormuTemizle();

            tlpSolBtn.Controls.Add(btnEkle, 0, 0);
            tlpSolBtn.Controls.Add(btnGuncelle, 1, 0);
            tlpSolBtn.Controls.Add(btnTemizle, 2, 0);

            // Kaydırılabilir Form İçeriği
            Panel pnlFormScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(0, 2, 4, 6)
            };

            TableLayoutPanel tlpForm = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                BackColor = Color.White
            };
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            // Satır 1: Kategori | Zorluk | Doğru
            TableLayoutPanel tlpUstSecim = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0, 2, 0, 6),
                BackColor = Color.White
            };
            tlpUstSecim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlpUstSecim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tlpUstSecim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tlpUstSecim.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
            tlpUstSecim.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));

            tlpUstSecim.Controls.Add(YeniLabel("KATEGORİ"), 0, 0);
            tlpUstSecim.Controls.Add(YeniLabel("ZORLUK"), 1, 0);
            tlpUstSecim.Controls.Add(YeniLabel("DOĞRU"), 2, 0);

            cmbKategori = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 8, 2),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbZorluk = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 2, 8, 2),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbZorluk.Items.AddRange(new object[] { "A2", "B1", "B2", "C1" });
            cmbZorluk.SelectedIndex = 2;

            cmbDogru = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 2, 0, 2),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbDogru.Items.AddRange(new object[] { "A", "B", "C", "D", "E" });
            cmbDogru.SelectedIndex = 0;

            tlpUstSecim.Controls.Add(cmbKategori, 0, 1);
            tlpUstSecim.Controls.Add(cmbZorluk, 1, 1);
            tlpUstSecim.Controls.Add(cmbDogru, 2, 1);

            tlpForm.Controls.Add(tlpUstSecim);

            // Soru Metni
            tlpForm.Controls.Add(YeniLabel("SORU METNİ", new Padding(0, 6, 0, 3)));
            txtSoru = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 76,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = _renkKoyu,
                Margin = new Padding(0, 0, 0, 8)
            };
            tlpForm.Controls.Add(txtSoru);

            // Şıklar A - E
            tlpForm.Controls.Add(YeniLabel("SEÇENEKLER", new Padding(0, 2, 0, 3)));
            txtA = SikEkle(tlpForm, "A)");
            txtB = SikEkle(tlpForm, "B)");
            txtC = SikEkle(tlpForm, "C)");
            txtD = SikEkle(tlpForm, "D)");
            txtE = SikEkle(tlpForm, "E)");

            // Çözüm Açıklaması
            tlpForm.Controls.Add(YeniLabel("ÇÖZÜM AÇIKLAMASI (İSTEĞE BAĞLI)", new Padding(0, 8, 0, 3)));
            txtAciklama = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 60,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = _renkKoyu,
                Margin = new Padding(0, 0, 0, 4)
            };
            tlpForm.Controls.Add(txtAciklama);

            pnlFormScroll.Controls.Add(tlpForm);
            pnlSol.Controls.Add(pnlFormScroll);
            pnlSol.Controls.Add(tlpSolBtn);
            pnlSol.Controls.Add(lblSolBaslik);

            // ── SAĞ PANEL: Filtre Kartı + Soru Tablosu + Sil Butonu ──
            TableLayoutPanel tlpSag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 84f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));

            // Filtre Kartı
            Panel pnlFiltre = KartPanelOlustur(new Padding(0, 0, 0, 12), new Padding(16, 10, 16, 10));
            TableLayoutPanel tlpFiltre = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.White
            };
            tlpFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            tlpFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            tlpFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            tlpFiltre.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
            tlpFiltre.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpFiltre.Controls.Add(YeniLabel("ARA (SORU / ÇÖZÜM)"), 0, 0);
            tlpFiltre.Controls.Add(YeniLabel("KATEGORİ"), 1, 0);
            tlpFiltre.Controls.Add(YeniLabel("ZORLUK"), 2, 0);

            txtArama = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 12, 0),
                Font = new Font("Segoe UI", 9.8f),
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = _renkKoyu
            };
            txtArama.TextChanged += (s, e) => SorulariListele();

            cmbFiltreKategori = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 12, 0),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbFiltreKategori.SelectedIndexChanged += (s, e) => SorulariListele();

            cmbFiltreZorluk = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 0),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbFiltreZorluk.Items.AddRange(new object[] { "Tümü", "A2", "B1", "B2", "C1" });
            cmbFiltreZorluk.SelectedIndex = 0;
            cmbFiltreZorluk.SelectedIndexChanged += (s, e) => SorulariListele();

            tlpFiltre.Controls.Add(txtArama, 0, 1);
            tlpFiltre.Controls.Add(cmbFiltreKategori, 1, 1);
            tlpFiltre.Controls.Add(cmbFiltreZorluk, 2, 1);
            pnlFiltre.Controls.Add(tlpFiltre);

            // Tablo Kartı
            Panel pnlTabloKart = KartPanelOlustur(new Padding(0, 0, 0, 10), new Padding(12, 10, 12, 10));
            dgvSorular = new DataGridView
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

            dgvSorular.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSorular.ColumnHeadersHeight = 38;
            dgvSorular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSorular.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _renkKoyu,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = _renkKoyu,
                SelectionForeColor = Color.White
            };

            dgvSorular.RowTemplate.Height = 34;
            dgvSorular.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = _renkKoyu,
                Font = new Font("Segoe UI", 9.2f),
                SelectionBackColor = Color.FromArgb(238, 242, 255),
                SelectionForeColor = _renkKoyu,
                Padding = new Padding(8, 0, 0, 0)
            };
            dgvSorular.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = _renkKoyu,
                SelectionBackColor = Color.FromArgb(238, 242, 255),
                SelectionForeColor = _renkKoyu,
                Padding = new Padding(8, 0, 0, 0)
            };
            dgvSorular.CellClick += DgvSorular_CellClick;
            pnlTabloKart.Controls.Add(dgvSorular);

            // Alt Sil Butonu
            Button btnSil = ModernButon("Seçili Soruyu Sil", _renkKirmizi, _renkKirmiziHover, Color.White, new Padding(0, 2, 0, 0));
            btnSil.Click += BtnSil_Click;

            tlpSag.Controls.Add(pnlFiltre, 0, 0);
            tlpSag.Controls.Add(pnlTabloKart, 0, 1);
            tlpSag.Controls.Add(btnSil, 0, 2);

            tlpAna.Controls.Add(pnlSol, 0, 0);
            tlpAna.Controls.Add(tlpSag, 1, 0);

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

        private Button ModernButon(string text, Color normalBg, Color hoverBg, Color foreColor, Padding margin)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = margin,
                BackColor = normalBg,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            YuvarlatBagla(btn, 9);
            btn.MouseEnter += (s, e) => btn.BackColor = hoverBg;
            btn.MouseLeave += (s, e) => btn.BackColor = normalBg;
            return btn;
        }

        private Label YeniLabel(string text, Padding? margin = null)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = margin ?? new Padding(0),
                Font = new Font("Segoe UI", 7.6f, FontStyle.Bold),
                ForeColor = _renkAltMetin
            };
        }

        private TextBox SikEkle(TableLayoutPanel tlpForm, string etiket)
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 32,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 1, 0, 3),
                BackColor = Color.White
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28f));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            Label lbl = new Label
            {
                Text = etiket,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = _renkKoyu
            };

            TextBox txt = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 0, 0),
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = _renkKoyu
            };

            row.Controls.Add(lbl, 0, 0);
            row.Controls.Add(txt, 1, 0);
            tlpForm.Controls.Add(row);
            return txt;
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

        private void KategorileriYukle()
        {
            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, KategoriAdi FROM Kategoriler ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();

            var dt = new DataTable();
            dt.Load(r);

            cmbKategori.DataSource = dt.Copy();
            cmbKategori.DisplayMember = "KategoriAdi";
            cmbKategori.ValueMember = "Id";

            var dtFiltre = dt.Copy();
            var tumuRow = dtFiltre.NewRow();
            tumuRow["Id"] = 0;
            tumuRow["KategoriAdi"] = "Tümü";
            dtFiltre.Rows.InsertAt(tumuRow, 0);

            cmbFiltreKategori.DataSource = dtFiltre;
            cmbFiltreKategori.DisplayMember = "KategoriAdi";
            cmbFiltreKategori.ValueMember = "Id";
            cmbFiltreKategori.SelectedIndex = 0;
        }

        private void SorulariListele()
        {
            if (cmbFiltreKategori.SelectedValue == null || cmbFiltreZorluk.SelectedItem == null)
                return;

            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();

            string arama = txtArama.Text.Trim();
            int filtreKatId = cmbFiltreKategori.SelectedValue is int id ? id : 0;
            string filtreZorluk = cmbFiltreZorluk.SelectedItem.ToString() ?? "Tümü";

            string sql = @"
                SELECT s.Id, k.KategoriAdi AS 'Kategori', s.ZorlukSeviyesi AS 'Zorluk',
                       s.DogruCevap AS 'Doğru', s.SoruMetni AS 'Soru'
                FROM Sorular s
                INNER JOIN Kategoriler k ON s.KategoriId = k.Id
                WHERE 1=1";

            using var cmd = new SqliteCommand();
            cmd.Connection = conn;

            if (!string.IsNullOrEmpty(arama))
            {
                sql += " AND (s.SoruMetni LIKE @arama OR COALESCE(s.CozumAciklamasi, '') LIKE @arama)";
                cmd.Parameters.AddWithValue("@arama", $"%{arama}%");
            }

            if (filtreKatId > 0)
            {
                sql += " AND s.KategoriId = @katId";
                cmd.Parameters.AddWithValue("@katId", filtreKatId);
            }

            if (filtreZorluk != "Tümü")
            {
                sql += " AND s.ZorlukSeviyesi = @zorluk";
                cmd.Parameters.AddWithValue("@zorluk", filtreZorluk);
            }

            sql += " ORDER BY s.Id DESC";
            cmd.CommandText = sql;

            using var r = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(r);
            dgvSorular.DataSource = dt;

            if (dgvSorular.Columns.Contains("Id"))
                dgvSorular.Columns["Id"]!.Visible = false;
        }

        private void DgvSorular_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int soruId = Convert.ToInt32(dgvSorular.Rows[e.RowIndex].Cells["Id"].Value);
            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();

            using var cmd = new SqliteCommand(@"
                SELECT KategoriId, ZorlukSeviyesi, DogruCevap, SoruMetni,
                       SecenekA, SecenekB, SecenekC, SecenekD, SecenekE, COALESCE(CozumAciklamasi, '')
                FROM Sorular WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", soruId);

            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                _seciliSoruId = soruId;
                cmbKategori.SelectedValue = r.GetInt32(0);
                cmbZorluk.SelectedItem = r.GetString(1);
                cmbDogru.SelectedItem = r.GetString(2);
                txtSoru.Text = r.GetString(3);
                txtA.Text = r.GetString(4);
                txtB.Text = r.GetString(5);
                txtC.Text = r.GetString(6);
                txtD.Text = r.GetString(7);
                txtE.Text = r.GetString(8);
                txtAciklama.Text = r.GetString(9);
            }
        }

        private bool AlanlarGecerliMi()
        {
            if (string.IsNullOrWhiteSpace(txtSoru.Text) ||
                string.IsNullOrWhiteSpace(txtA.Text) ||
                string.IsNullOrWhiteSpace(txtB.Text) ||
                string.IsNullOrWhiteSpace(txtC.Text) ||
                string.IsNullOrWhiteSpace(txtD.Text) ||
                string.IsNullOrWhiteSpace(txtE.Text))
            {
                MessageBox.Show("Soru metni ve tüm şıklar (A-E) doldurulmalıdır.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (!AlanlarGecerliMi()) return;

            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();

            string sql = @"
                INSERT INTO Sorular (KategoriId, SoruMetni, SecenekA, SecenekB, SecenekC, SecenekD, SecenekE, DogruCevap, CozumAciklamasi, ZorlukSeviyesi)
                VALUES (@kat, @soru, @a, @b, @c, @d, @e, @dogru, @aciklama, @zorluk)";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kat", Convert.ToInt32(cmbKategori.SelectedValue));
            cmd.Parameters.AddWithValue("@soru", txtSoru.Text.Trim());
            cmd.Parameters.AddWithValue("@a", txtA.Text.Trim());
            cmd.Parameters.AddWithValue("@b", txtB.Text.Trim());
            cmd.Parameters.AddWithValue("@c", txtC.Text.Trim());
            cmd.Parameters.AddWithValue("@d", txtD.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtE.Text.Trim());
            cmd.Parameters.AddWithValue("@dogru", cmbDogru.SelectedItem?.ToString() ?? "A");
            cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
            cmd.Parameters.AddWithValue("@zorluk", cmbZorluk.SelectedItem?.ToString() ?? "B2");
            cmd.ExecuteNonQuery();

            MessageBox.Show("Soru başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            SorulariListele();
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (_seciliSoruId == null)
            {
                MessageBox.Show("Güncellemek için önce sağdaki listeden bir soruya tıklayın.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!AlanlarGecerliMi()) return;

            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();

            string sql = @"
                UPDATE Sorular
                SET KategoriId = @kat, SoruMetni = @soru,
                    SecenekA = @a, SecenekB = @b, SecenekC = @c, SecenekD = @d, SecenekE = @e,
                    DogruCevap = @dogru, CozumAciklamasi = @aciklama, ZorlukSeviyesi = @zorluk
                WHERE Id = @id";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", _seciliSoruId.Value);
            cmd.Parameters.AddWithValue("@kat", Convert.ToInt32(cmbKategori.SelectedValue));
            cmd.Parameters.AddWithValue("@soru", txtSoru.Text.Trim());
            cmd.Parameters.AddWithValue("@a", txtA.Text.Trim());
            cmd.Parameters.AddWithValue("@b", txtB.Text.Trim());
            cmd.Parameters.AddWithValue("@c", txtC.Text.Trim());
            cmd.Parameters.AddWithValue("@d", txtD.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtE.Text.Trim());
            cmd.Parameters.AddWithValue("@dogru", cmbDogru.SelectedItem?.ToString() ?? "A");
            cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
            cmd.Parameters.AddWithValue("@zorluk", cmbZorluk.SelectedItem?.ToString() ?? "B2");
            cmd.ExecuteNonQuery();

            MessageBox.Show("Soru güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            SorulariListele();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvSorular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silmek için listeden bir soru seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili soruyu silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int soruId = Convert.ToInt32(dgvSorular.SelectedRows[0].Cells["Id"].Value);
            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();

            using (var delYanlis = new SqliteCommand("DELETE FROM YanlisSorular WHERE SoruId = @id", conn))
            {
                delYanlis.Parameters.AddWithValue("@id", soruId);
                delYanlis.ExecuteNonQuery();
            }
            using (var delDetay = new SqliteCommand("DELETE FROM SinavDetaylari WHERE SoruId = @id", conn))
            {
                delDetay.Parameters.AddWithValue("@id", soruId);
                delDetay.ExecuteNonQuery();
            }
            using (var cmd = new SqliteCommand("DELETE FROM Sorular WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", soruId);
                cmd.ExecuteNonQuery();
            }

            FormuTemizle();
            SorulariListele();
        }

        private void FormuTemizle()
        {
            _seciliSoruId = null;
            txtSoru.Clear();
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtD.Clear();
            txtE.Clear();
            txtAciklama.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            cmbZorluk.SelectedIndex = 2;
            cmbDogru.SelectedIndex = 0;
        }
    }
}
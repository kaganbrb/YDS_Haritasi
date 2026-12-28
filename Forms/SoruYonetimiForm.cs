using System;
using System.Data;
using System.Drawing;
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

        public SoruYonetimiForm()
        {
            InitializeComponent();
            KategorileriYukle();
            SorulariListele();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI - Soru Bankası Yönetimi";
            this.Size = new Size(1120, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(28, 45, 82)
            };
            pnlTop.Controls.Add(new Label
            {
                Text = "Soru Bankası Yönetimi (Admin)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 13),
                AutoSize = true
            });

            // Sol Panel: Ekleme / Güncelleme Formu
            Panel pnlSol = new Panel
            {
                Location = new Point(15, 70),
                Size = new Size(440, 555),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            int y = 12;
            pnlSol.Controls.Add(YeniLabel("Kategori:", 15, y));
            cmbKategori = new ComboBox
            {
                Location = new Point(15, y + 20),
                Size = new Size(200, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnlSol.Controls.Add(cmbKategori);

            pnlSol.Controls.Add(YeniLabel("Zorluk:", 230, y));
            cmbZorluk = new ComboBox
            {
                Location = new Point(230, y + 20),
                Size = new Size(90, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbZorluk.Items.AddRange(new object[] { "A2", "B1", "B2", "C1" });
            cmbZorluk.SelectedIndex = 2;
            pnlSol.Controls.Add(cmbZorluk);

            pnlSol.Controls.Add(YeniLabel("Doğru:", 335, y));
            cmbDogru = new ComboBox
            {
                Location = new Point(335, y + 20),
                Size = new Size(85, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDogru.Items.AddRange(new object[] { "A", "B", "C", "D", "E" });
            cmbDogru.SelectedIndex = 0;
            pnlSol.Controls.Add(cmbDogru);

            y += 56;
            pnlSol.Controls.Add(YeniLabel("Soru Metni:", 15, y));
            txtSoru = new TextBox
            {
                Location = new Point(15, y + 20),
                Size = new Size(405, 72),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            pnlSol.Controls.Add(txtSoru);

            y += 100;
            txtA = SikEkle(pnlSol, "A)", ref y);
            txtB = SikEkle(pnlSol, "B)", ref y);
            txtC = SikEkle(pnlSol, "C)", ref y);
            txtD = SikEkle(pnlSol, "D)", ref y);
            txtE = SikEkle(pnlSol, "E)", ref y);

            pnlSol.Controls.Add(YeniLabel("Çözüm Açıklaması (İsteğe Bağlı):", 15, y));
            txtAciklama = new TextBox
            {
                Location = new Point(15, y + 20),
                Size = new Size(405, 48),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            pnlSol.Controls.Add(txtAciklama);

            Button btnEkle = new Button
            {
                Text = "Yeni Ekle",
                Location = new Point(15, 495),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;
            pnlSol.Controls.Add(btnEkle);

            Button btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(153, 495),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Click += BtnGuncelle_Click;
            pnlSol.Controls.Add(btnGuncelle);

            Button btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(290, 495),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => FormuTemizle();
            pnlSol.Controls.Add(btnTemizle);

            // Sağ Üst: Arama ve Filtreleme Alanı
            Panel pnlFiltre = new Panel
            {
                Location = new Point(470, 70),
                Size = new Size(620, 62),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlFiltre.Controls.Add(YeniLabel("Ara (Soru / Çözüm):", 12, 8));
            txtArama = new TextBox
            {
                Location = new Point(12, 28),
                Size = new Size(250, 26)
            };
            txtArama.TextChanged += (s, e) => SorulariListele();
            pnlFiltre.Controls.Add(txtArama);

            pnlFiltre.Controls.Add(YeniLabel("Kategori:", 276, 8));
            cmbFiltreKategori = new ComboBox
            {
                Location = new Point(276, 28),
                Size = new Size(175, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFiltreKategori.SelectedIndexChanged += (s, e) => SorulariListele();
            pnlFiltre.Controls.Add(cmbFiltreKategori);

            pnlFiltre.Controls.Add(YeniLabel("Zorluk:", 465, 8));
            cmbFiltreZorluk = new ComboBox
            {
                Location = new Point(465, 28),
                Size = new Size(140, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFiltreZorluk.Items.AddRange(new object[] { "Tümü", "A2", "B1", "B2", "C1" });
            cmbFiltreZorluk.SelectedIndex = 0;
            cmbFiltreZorluk.SelectedIndexChanged += (s, e) => SorulariListele();
            pnlFiltre.Controls.Add(cmbFiltreZorluk);

            // Sağ Orta: Soru Listesi Tablosu
            dgvSorular = new DataGridView
            {
                Location = new Point(470, 142),
                Size = new Size(620, 430),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };
            dgvSorular.CellClick += DgvSorular_CellClick;

            Button btnSil = new Button
            {
                Text = "Seçili Soruyu Sil",
                Location = new Point(470, 582),
                Size = new Size(620, 42),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            this.Controls.AddRange(new Control[] { pnlTop, pnlSol, pnlFiltre, dgvSorular, btnSil });
        }

        private Label YeniLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60)
            };
        }

        private TextBox SikEkle(Panel pnl, string etiket, ref int y)
        {
            pnl.Controls.Add(new Label
            {
                Text = etiket,
                Location = new Point(15, y + 4),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            var txt = new TextBox
            {
                Location = new Point(45, y),
                Size = new Size(375, 24)
            };
            pnl.Controls.Add(txt);
            y += 33;
            return txt;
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
                dgvSorular.Columns["Id"].Visible = false;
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
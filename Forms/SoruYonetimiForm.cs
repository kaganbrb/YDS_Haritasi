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
        private TextBox txtA = null!;
        private TextBox txtB = null!;
        private TextBox txtC = null!;
        private TextBox txtD = null!;
        private TextBox txtE = null!;
        private TextBox txtAciklama = null!;
        private DataGridView dgvSorular = null!;

        public SoruYonetimiForm()
        {
            InitializeComponent();
            KategorileriYukle();
            SorulariListele();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI - Soru Bankası Yönetimi";
            this.Size = new Size(1050, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Üst Başlık
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(28, 45, 82)
            };

            Label lblBaslik = new Label
            {
                Text = "⚙️  Soru Bankası Yönetimi (Admin)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 13),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblBaslik);

            // Sol Panel: Soru Ekleme Formu
            Panel pnlSol = new Panel
            {
                Location = new Point(15, 70),
                Size = new Size(440, 535),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            int y = 12;
            pnlSol.Controls.Add(YeniLabel("Kategori:", 15, y));
            cmbKategori = new ComboBox
            {
                Location = new Point(15, y + 20),
                Size = new Size(200, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlSol.Controls.Add(cmbKategori);

            pnlSol.Controls.Add(YeniLabel("Zorluk:", 230, y));
            cmbZorluk = new ComboBox
            {
                Location = new Point(230, y + 20),
                Size = new Size(90, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbZorluk.Items.AddRange(new object[] { "A2", "B1", "B2", "C1" });
            cmbZorluk.SelectedIndex = 2;
            pnlSol.Controls.Add(cmbZorluk);

            pnlSol.Controls.Add(YeniLabel("Doğru:", 335, y));
            cmbDogru = new ComboBox
            {
                Location = new Point(335, y + 20),
                Size = new Size(85, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbDogru.Items.AddRange(new object[] { "A", "B", "C", "D", "E" });
            cmbDogru.SelectedIndex = 0;
            pnlSol.Controls.Add(cmbDogru);

            y += 58;
            pnlSol.Controls.Add(YeniLabel("Soru Metni:", 15, y));
            txtSoru = new TextBox
            {
                Location = new Point(15, y + 20),
                Size = new Size(405, 75),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlSol.Controls.Add(txtSoru);

            y += 105;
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
                Font = new Font("Segoe UI", 9f)
            };
            pnlSol.Controls.Add(txtAciklama);

            Button btnEkle = new Button
            {
                Text = "➕  Soruyu Kaydet",
                Location = new Point(15, 478),
                Size = new Size(405, 40),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;
            pnlSol.Controls.Add(btnEkle);

            // Sağ Panel: Soru Listesi
            dgvSorular = new DataGridView
            {
                Location = new Point(470, 70),
                Size = new Size(550, 480),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };

            Button btnSil = new Button
            {
                Text = "🗑️  Seçili Soruyu Sil",
                Location = new Point(470, 562),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            Button btnKapat = new Button
            {
                Text = "Geri Dön",
                Location = new Point(880, 562),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(28, 45, 82),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();

            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlSol);
            this.Controls.Add(dgvSorular);
            this.Controls.Add(btnSil);
            this.Controls.Add(btnKapat);
        }

        private Label YeniLabel(string text, int x, int y) => new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 60, 60)
        };

        private TextBox SikEkle(Panel pnl, string etiket, ref int y)
        {
            pnl.Controls.Add(YeniLabel(etiket, 15, y + 4));
            var txt = new TextBox
            {
                Location = new Point(42, y),
                Size = new Size(378, 25),
                Font = new Font("Segoe UI", 9.5f)
            };
            pnl.Controls.Add(txt);
            y += 33;
            return txt;
        }

        private void KategorileriYukle()
        {
            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT Id, KategoriAdi FROM Kategoriler ORDER BY Id", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    cmbKategori.DisplayMember = "KategoriAdi";
                    cmbKategori.ValueMember = "Id";
                    cmbKategori.DataSource = dt;
                }
            }
        }

        private void SorulariListele()
        {
            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.Id, k.KategoriAdi AS Kategori, s.SoruMetni AS Soru,
                           s.DogruCevap AS Cevap, s.ZorlukSeviyesi AS Zorluk
                    FROM Sorular s
                    INNER JOIN Kategoriler k ON s.KategoriId = k.Id
                    ORDER BY s.Id DESC";

                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    dgvSorular.DataSource = dt;
                }
            }
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoru.Text) ||
                string.IsNullOrWhiteSpace(txtA.Text) ||
                string.IsNullOrWhiteSpace(txtB.Text) ||
                string.IsNullOrWhiteSpace(txtC.Text) ||
                string.IsNullOrWhiteSpace(txtD.Text) ||
                string.IsNullOrWhiteSpace(txtE.Text))
            {
                MessageBox.Show("Lütfen soru metnini ve tüm şıkları (A–E) doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Sorular (KategoriId, SoruMetni, SecenekA, SecenekB, SecenekC, SecenekD, SecenekE, DogruCevap, CozumAciklamasi, ZorlukSeviyesi)
                    VALUES (@kat, @soru, @a, @b, @c, @d, @e, @dogru, @aciklama, @zorluk)";

                using (var cmd = new SqliteCommand(sql, conn))
                {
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
                }
            }

            txtSoru.Clear(); txtA.Clear(); txtB.Clear(); txtC.Clear(); txtD.Clear(); txtE.Clear(); txtAciklama.Clear();
            SorulariListele();
            MessageBox.Show("Soru veritabanına kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvSorular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz soruyu tablodan seçin.", "Uyarı");
                return;
            }

            int soruId = Convert.ToInt32(dgvSorular.SelectedRows[0].Cells["Id"].Value);
            using (var conn = new SqliteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("DELETE FROM Sorular WHERE Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", soruId);
                    cmd.ExecuteNonQuery();
                }
            }

            SorulariListele();
        }
    }
}

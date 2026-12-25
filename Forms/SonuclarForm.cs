using System;
using System.Data;
using System.Drawing;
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
        private FlowLayoutPanel flpGrafik = null!;

        public SonuclarForm(Kullanici kullanici)
        {
            _aktifKullanici = kullanici;
            InitializeComponent();
            SonuclariYukle();
            KategoriGrafikYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI - Sonuçlar ve Başarı Analizi";
            this.Size = new Size(880, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(28, 45, 82) };
            pnlTop.Controls.Add(new Label { Text = $"📊  {_aktifKullanici.AdSoyad} - Geçmiş Sonuçlar & Analiz", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 14), AutoSize = true });

            dgvSonuclar = new DataGridView
            {
                Location = new Point(25, 75), Size = new Size(815, 240),
                BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false
            };
            dgvSonuclar.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    int sid = Convert.ToInt32(dgvSonuclar.Rows[e.RowIndex].Cells["Id"].Value);
                    new CozumIncelemeForm(sid).ShowDialog();
                }
            };

            Label lblIpucu = new Label { Text = "💡 Çözümleri incelemek için bir sınava çift tıklayın.", Location = new Point(25, 320), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9, FontStyle.Italic) };

            Label lblGrafikBaslik = new Label { Text = "Kategori Bazlı Başarı Yüzdeleri", Location = new Point(25, 350), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(28, 45, 82) };

            flpGrafik = new FlowLayoutPanel { Location = new Point(25, 380), Size = new Size(815, 180), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, AutoScroll = true, Padding = new Padding(12) };

            this.Controls.AddRange(new Control[] { pnlTop, dgvSonuclar, lblIpucu, lblGrafikBaslik, flpGrafik });
        }

        private void SonuclariYukle()
        {
            using var conn = new SqliteConnection(DatabaseHelper.ConnectionString);
            conn.Open();
            string sql = "SELECT Id, Tarih AS 'Tarih', ToplamSoru AS 'Soru', DogruSayisi AS 'Doğru', YanlisSayisi AS 'Yanlış', Puan AS 'Puan' FROM Sinavlar WHERE KullaniciId = @uid ORDER BY Id DESC";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", _aktifKullanici.Id);
            using var r = cmd.ExecuteReader();
            var dt = new DataTable(); dt.Load(r);
            dgvSonuclar.DataSource = dt;
            if (dgvSonuclar.Columns.Contains("Id")) dgvSonuclar.Columns["Id"].Visible = false;
        }

        private void KategoriGrafikYukle()
        {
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
            while (r.Read())
            {
                string kat = r.GetString(0);
                int top = r.GetInt32(1);
                int dog = r.GetInt32(2);
                int yuzde = top > 0 ? (int)Math.Round(dog * 100.0 / top) : 0;

                Panel row = new Panel { Size = new Size(760, 26), Margin = new Padding(0, 2, 0, 4) };
                row.Controls.Add(new Label { Text = $"{kat}: %{yuzde} ({dog}/{top})", Location = new Point(0, 4), Width = 240, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
                row.Controls.Add(new ProgressBar { Location = new Point(250, 3), Size = new Size(490, 20), Minimum = 0, Maximum = 100, Value = yuzde });
                flpGrafik.Controls.Add(row);
            }
        }
    }
}
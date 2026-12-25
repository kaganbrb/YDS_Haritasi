using System;
using System.Collections.Generic;
using System.Drawing;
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
        private int _aktifIndex = 0;

        private System.Windows.Forms.Timer _timer = null!;
        private int _kalanSaniye;

        private Label lblSoruNo = null!, lblKategori = null!, lblSure = null!, lblSoruMetni = null!;
        private RadioButton rbA = null!, rbB = null!, rbC = null!, rbD = null!, rbE = null!;
        private Button btnOnceki = null!, btnSonraki = null!, btnBitir = null!;
        private FlowLayoutPanel flpHarita = null!;

        public SinavForm(Kullanici kullanici, string? kategoriFiltre = null, bool sadeceYanlislar = false)
        {
            _aktifKullanici = kullanici;
            _kategoriFiltre = kategoriFiltre;
            _sadeceYanlislar = sadeceYanlislar;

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
            this.Text = "YDS HARİTASI - Sınav Ekranı";
            this.Size = new Size(1120, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(28, 45, 82) };
            lblSoruNo = new Label { Text = "Soru 1 / 1", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(25, 16), AutoSize = true };
            lblKategori = new Label { Text = "Kategori: -", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(200, 215, 240), Location = new Point(200, 20), AutoSize = true };
            lblSure = new Label { Text = "⏱ 03:00:00", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(255, 220, 100), Location = new Point(950, 16), AutoSize = true };
            pnlTop.Controls.AddRange(new Control[] { lblSoruNo, lblKategori, lblSure });

            Panel pnlSoru = new Panel { Location = new Point(25, 80), Size = new Size(780, 165), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(14) };
            lblSoruMetni = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(35, 35, 35), BackColor = Color.White };
            pnlSoru.Controls.Add(lblSoruMetni);

            Panel pnlSiklar = new Panel { Location = new Point(25, 260), Size = new Size(780, 245), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            rbA = SikOlustur(pnlSiklar, 18);
            rbB = SikOlustur(pnlSiklar, 62);
            rbC = SikOlustur(pnlSiklar, 106);
            rbD = SikOlustur(pnlSiklar, 150);
            rbE = SikOlustur(pnlSiklar, 194);

            // Sağ Panel: Soru Haritası (Optik Form)
            Panel pnlHaritaWrap = new Panel { Location = new Point(820, 80), Size = new Size(265, 425), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlHaritaWrap.Controls.Add(new Label { Text = "SORU HARİTASI", Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(28, 45, 82), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            flpHarita = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(6) };
            pnlHaritaWrap.Controls.Add(flpHarita);

            btnOnceki = new Button { Text = "⬅  Önceki", Location = new Point(25, 525), Size = new Size(150, 44), BackColor = Color.FromArgb(100, 110, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnOnceki.FlatAppearance.BorderSize = 0;
            btnOnceki.Click += (s, e) => { CevabiKaydet(); if (_aktifIndex > 0) { _aktifIndex--; SoruGoster(_aktifIndex); } };

            btnSonraki = new Button { Text = "Sonraki  ➡", Location = new Point(190, 525), Size = new Size(150, 44), BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSonraki.FlatAppearance.BorderSize = 0;
            btnSonraki.Click += (s, e) => { CevabiKaydet(); if (_aktifIndex < _sorular.Count - 1) { _aktifIndex++; SoruGoster(_aktifIndex); } };

            btnBitir = new Button { Text = "✔  Sınavı Bitir ve Çözümleri Gör", Location = new Point(800, 525), Size = new Size(285, 44), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnBitir.FlatAppearance.BorderSize = 0;
            btnBitir.Click += (s, e) => SinaviBitir();

            this.Controls.AddRange(new Control[] { pnlTop, pnlSoru, pnlSiklar, pnlHaritaWrap, btnOnceki, btnSonraki, btnBitir });
            this.FormClosing += (s, e) => _timer?.Stop();
        }

        private RadioButton SikOlustur(Panel pnl, int y)
        {
            var rb = new RadioButton { Location = new Point(20, y), Size = new Size(740, 32), Font = new Font("Segoe UI", 10f), Cursor = Cursors.Hand };
            rb.CheckedChanged += (s, e) => { if (rb.Checked) { CevabiKaydet(); HaritaRenkGuncelle(); } };
            pnl.Controls.Add(rb);
            return rb;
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
                    Size = new Size(36, 30),
                    Margin = new Padding(2),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    BackColor = Color.White,
                    Cursor = Cursors.Hand
                };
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
                if (i == _aktifIndex) { btn.BackColor = Color.FromArgb(28, 45, 82); btn.ForeColor = Color.White; }
                else if (_kullaniciCevaplari.ContainsKey(_sorular[i].Id)) { btn.BackColor = Color.FromArgb(39, 174, 96); btn.ForeColor = Color.White; }
                else { btn.BackColor = Color.White; btn.ForeColor = Color.Black; }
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
            lblKategori.Text = $"Kategori: {s.KategoriAdi}  |  Seviye: {s.ZorlukSeviyesi}";
            lblSoruMetni.Text = s.SoruMetni;

            rbA.Text = $"A)  {s.SecenekA}"; rbB.Text = $"B)  {s.SecenekB}"; rbC.Text = $"C)  {s.SecenekC}";
            rbD.Text = $"D)  {s.SecenekD}"; rbE.Text = $"E)  {s.SecenekE}";

            rbA.Checked = rbB.Checked = rbC.Checked = rbD.Checked = rbE.Checked = false;
            if (_kullaniciCevaplari.TryGetValue(s.Id, out string? secim))
            {
                if (secim == "A") rbA.Checked = true; else if (secim == "B") rbB.Checked = true;
                else if (secim == "C") rbC.Checked = true; else if (secim == "D") rbD.Checked = true;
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
                lblSure.Text = $"⏱ {ts:hh\\:mm\\:ss}";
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
            new CozumIncelemeForm(sinavId).ShowDialog();
            this.Close();
        }
    }
}

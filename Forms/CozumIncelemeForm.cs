using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using YDS_Haritasi.Data;

namespace YDS_Haritasi.Forms
{
    public class CozumIncelemeForm : Form
    {
        private readonly int _sinavId;

        public CozumIncelemeForm(int sinavId)
        {
            _sinavId = sinavId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "YDS HARİTASI - Detaylı Çözüm İnceleme";
            this.Size = new Size(920, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(28, 45, 82) };
            pnlTop.Controls.Add(new Label
            {
                Text = "🔍  Sınav Sonrası Detaylı Çözüm İnceleme",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 14),
                AutoSize = true
            });

            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(15),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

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
                            string verilen = r.IsDBNull(2) || string.IsNullOrEmpty(r.GetString(2)) ? "BOŞ" : r.GetString(2);
                            string dogru = r.GetString(3);
                            bool dogruMu = r.GetInt32(4) == 1;
                            string aciklama = r.GetString(5);

                            Panel kart = new Panel
                            {
                                Width = 850,
                                AutoSize = true,
                                MinimumSize = new Size(850, 110),
                                BackColor = dogruMu ? Color.FromArgb(235, 250, 238) : Color.FromArgb(255, 240, 240),
                                BorderStyle = BorderStyle.FixedSingle,
                                Margin = new Padding(0, 0, 0, 12),
                                Padding = new Padding(12)
                            };

                            Label lbl = new Label
                            {
                                Text = $"Soru {no++} [{kat}] — {(dogruMu ? "✅ DOĞRU" : "❌ YANLIŞ / BOŞ")}\n" +
                                       $"{soru}\n\n" +
                                       $"Senin Cevabın: {verilen}   |   Doğru Cevap: {dogru}\n" +
                                       $"Çözüm: {aciklama}",
                                Font = new Font("Segoe UI", 9.5f),
                                AutoSize = true,
                                MaximumSize = new Size(820, 0)
                            };

                            kart.Controls.Add(lbl);
                            flp.Controls.Add(kart);
                        }
                    }
                }
            }

            this.Controls.Add(flp);
            this.Controls.Add(pnlTop);
        }
    }
}

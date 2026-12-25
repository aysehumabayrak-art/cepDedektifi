using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CepDedektifi;

public class Form1 : Form
{
    private const string BaglantiCumlesi =
        @"Server=(localdb)\MSSQLLocalDB;Database=CepDedektifiDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;";

    private static readonly CultureInfo TurkceKultur = CultureInfo.GetCultureInfo("tr-TR");

    private static readonly Dictionary<string, Color> KategoriRenkleri = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Eğlence"] = Color.FromArgb(59, 130, 246),
        ["Müzik"] = Color.FromArgb(16, 185, 129),
        ["Bulut Depolama"] = Color.FromArgb(139, 92, 246),
        ["Sağlık ve Spor"] = Color.FromArgb(245, 158, 11),
        ["Eğitim"] = Color.FromArgb(236, 72, 153)
    };

    private static readonly Color[] YedekRenkler =
    {
        Color.FromArgb(14, 165, 233),
        Color.FromArgb(239, 68, 68),
        Color.FromArgb(34, 197, 94),
        Color.FromArgb(168, 85, 247),
        Color.FromArgb(249, 115, 22),
        Color.FromArgb(100, 116, 139)
    };

    private ComboBox cmbKategori = null!;
    private ComboBox cmbDurum = null!;
    private Button btnFiltrele = null!;
    private DataGridView dgvAbonelikler = null!;
    private Label lblToplam = null!;
    private PictureBox picGrafik = null!;
    private Button btnYeniEkle = null!;
    private Button btnDuzenle = null!;
    private Button btnSil = null!;

    private Dictionary<string, decimal> _sonKategoriToplamlari = new();
    private bool _ilkYuklemeTamamlandi;

    public Form1()
    {
        ArayuzuOlustur();
        Load += Form1_Load;
    }

    private void ArayuzuOlustur()
    {
        Text = "CepDedektifi - Abonelik Takibi";
        Size = new Size(1160, 640);
        MinimumSize = new Size(980, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        // --- ÜST KISIM: Filtreleme Çubuğu ---
        Panel pnlUst = new Panel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = Color.White,
            Padding = new Padding(16, 12, 16, 12)
        };
        pnlUst.Paint += (s, e) =>
        {
            using Pen altCizgi = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawLine(altCizgi, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
        };

        Label lblUygulamaAdi = new Label
        {
            Text = "CepDedektifi",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(16, 20)
        };

        Label lblKategori = new Label
        {
            Text = "Kategori:",
            AutoSize = true,
            ForeColor = Color.FromArgb(51, 65, 85),
            Location = new Point(190, 25)
        };

        cmbKategori = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(255, 21),
            Width = 170
        };
        cmbKategori.Items.AddRange(new object[]
        {
            "Tümü",
            "Eğlence",
            "Müzik",
            "Bulut Depolama",
            "Sağlık ve Spor",
            "Eğitim"
        });
        cmbKategori.SelectedIndex = 0;

        Label lblDurum = new Label
        {
            Text = "Durum:",
            AutoSize = true,
            ForeColor = Color.FromArgb(51, 65, 85),
            Location = new Point(450, 25)
        };

        cmbDurum = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(505, 21),
            Width = 120
        };
        cmbDurum.Items.AddRange(new object[]
        {
            "Tümü",
            "Aktif",
            "Pasif"
        });
        cmbDurum.SelectedIndex = 0;

        btnFiltrele = new Button
        {
            Text = "Filtrele",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(645, 19),
            Size = new Size(110, 32),
            Cursor = Cursors.Hand
        };
        btnFiltrele.FlatAppearance.BorderSize = 0;
        btnFiltrele.Click += BtnFiltrele_Click;

        pnlUst.Controls.Add(lblUygulamaAdi);
        pnlUst.Controls.Add(lblKategori);
        pnlUst.Controls.Add(cmbKategori);
        pnlUst.Controls.Add(lblDurum);
        pnlUst.Controls.Add(cmbDurum);
        pnlUst.Controls.Add(btnFiltrele);

        // --- ALT KISIM: İşlem Butonları ---
        Panel pnlAlt = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 66,
            BackColor = Color.White,
            Padding = new Padding(16, 12, 16, 12)
        };
        pnlAlt.Paint += (s, e) =>
        {
            using Pen ustCizgi = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawLine(ustCizgi, 0, 0, pnlAlt.Width, 0);
        };

        btnYeniEkle = new Button
        {
            Text = "Yeni Ekle",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(22, 163, 74),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(16, 15),
            Size = new Size(125, 36),
            Enabled = true,
            Cursor = Cursors.Hand
        };
        btnYeniEkle.FlatAppearance.BorderSize = 0;
        btnYeniEkle.Click += BtnYeniEkle_Click;

        btnDuzenle = new Button
        {
            Text = "Düzenle",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(2, 132, 199),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(153, 15),
            Size = new Size(125, 36),
            Enabled = true,
            Cursor = Cursors.Hand
        };
        btnDuzenle.FlatAppearance.BorderSize = 0;
        btnDuzenle.Click += BtnDuzenle_Click;

        btnSil = new Button
        {
            Text = "Seçili Aboneliği Sil",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(290, 15),
            Size = new Size(175, 36),
            Cursor = Cursors.Hand
        };
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.Click += BtnSil_Click;

        pnlAlt.Controls.Add(btnYeniEkle);
        pnlAlt.Controls.Add(btnDuzenle);
        pnlAlt.Controls.Add(btnSil);

        // --- SAĞ KISIM: GDI+ Pasta Grafiği ---
        Panel pnlSag = new Panel
        {
            Dock = DockStyle.Right,
            Width = 440,
            Padding = new Padding(8, 14, 16, 14)
        };

        Panel pnlGrafikKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblGrafikBaslik = new Label
        {
            Text = "Kategorilere Göre Aktif Harcama Dağılımı",
            Dock = DockStyle.Top,
            Height = 42,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(14, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        picGrafik = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            SizeMode = PictureBoxSizeMode.Normal
        };
        picGrafik.Resize += PicGrafik_Resize;

        pnlGrafikKart.Controls.Add(picGrafik);
        pnlGrafikKart.Controls.Add(lblGrafikBaslik);
        pnlSag.Controls.Add(pnlGrafikKart);

        // --- SOL/ORTA KISIM: DataGridView ve Toplam Gider ---
        Panel pnlSol = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 14, 8, 14)
        };

        Panel pnlListeKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        dgvAbonelikler = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(226, 232, 240)
        };

        dgvAbonelikler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        dgvAbonelikler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvAbonelikler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgvAbonelikler.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvAbonelikler.ColumnHeadersHeight = 36;
        dgvAbonelikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvAbonelikler.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
        dgvAbonelikler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        dgvAbonelikler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvAbonelikler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvAbonelikler.RowTemplate.Height = 32;

        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            FillWeight = 8
        });
        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPlatformAdi",
            HeaderText = "Platform Adı",
            FillWeight = 23
        });
        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colKategori",
            HeaderText = "Kategori",
            FillWeight = 20
        });
        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colAylikUcret",
            HeaderText = "Aylık Ücret",
            FillWeight = 14,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colBaslangicTarihi",
            HeaderText = "Başlangıç Tarihi",
            FillWeight = 13,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colBitisTarihi",
            HeaderText = "Bitiş Tarihi",
            FillWeight = 13,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvAbonelikler.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colAktifMi",
            HeaderText = "Durum",
            FillWeight = 9,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        lblToplam = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 46,
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = Color.FromArgb(30, 58, 138),
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Text = "Toplam Aylık Aktif Gider: 0,00 TL",
            Padding = new Padding(14, 0, 14, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblToplam.Paint += (s, e) =>
        {
            using Pen ustCizgi = new Pen(Color.FromArgb(191, 219, 254), 1);
            e.Graphics.DrawLine(ustCizgi, 0, 0, lblToplam.Width, 0);
        };

        pnlListeKart.Controls.Add(dgvAbonelikler);
        pnlListeKart.Controls.Add(lblToplam);
        pnlSol.Controls.Add(pnlListeKart);

        // WinForms dock sırası: Fill en önce, Top/Bottom en sonra eklenir.
        Controls.Add(pnlSol);
        Controls.Add(pnlSag);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        _ilkYuklemeTamamlandi = true;
        AbonelikleriYukle();
    }

    private void BtnFiltrele_Click(object? sender, EventArgs e)
    {
        AbonelikleriYukle();
    }

    private void PicGrafik_Resize(object? sender, EventArgs e)
    {
        if (_ilkYuklemeTamamlandi)
        {
            PastaGrafigiCiz(_sonKategoriToplamlari);
        }
    }

    private void AbonelikleriYukle()
    {
        SqlConnection? baglanti = null;
        SqlCommand? komut = null;
        SqlDataReader? okuyucu = null;

        try
        {
            Cursor = Cursors.WaitCursor;

            string seciliKategori = cmbKategori.SelectedItem?.ToString() ?? "Tümü";
            string seciliDurum = cmbDurum.SelectedItem?.ToString() ?? "Tümü";

            List<string> kosullar = new List<string>();
            if (seciliKategori != "Tümü")
            {
                kosullar.Add("Kategori = @Kategori");
            }

            if (seciliDurum == "Aktif")
            {
                kosullar.Add("AktifMi = 1");
            }
            else if (seciliDurum == "Pasif")
            {
                kosullar.Add("AktifMi = 0");
            }

            string sql = "SELECT Id, PlatformAdi, Kategori, AylikUcret, BaslangicTarihi, BitisTarihi, AktifMi FROM dbo.Abonelikler";
            if (kosullar.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", kosullar);
            }
            sql += " ORDER BY Id ASC;";

            baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();

            komut = new SqlCommand(sql, baglanti);
            if (seciliKategori != "Tümü")
            {
                komut.Parameters.Add("@Kategori", SqlDbType.NVarChar, 50).Value = seciliKategori;
            }

            okuyucu = komut.ExecuteReader();

            dgvAbonelikler.Rows.Clear();
            decimal toplamAktifGider = 0m;
            Dictionary<string, decimal> kategoriToplamlari = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            while (okuyucu.Read())
            {
                int id = okuyucu.GetInt32(0);
                string platformAdi = okuyucu.GetString(1);
                string kategori = okuyucu.GetString(2);
                decimal aylikUcret = okuyucu.GetDecimal(3);
                DateTime baslangicTarihi = okuyucu.GetDateTime(4).Date;
                DateTime bitisTarihi = okuyucu.GetDateTime(5).Date;
                bool aktifMi = okuyucu.GetBoolean(6);

                int satirIndex = dgvAbonelikler.Rows.Add(
                    id,
                    platformAdi,
                    kategori,
                    aylikUcret.ToString("N2", TurkceKultur) + " TL",
                    baslangicTarihi.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    bitisTarihi.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    aktifMi ? "Aktif" : "Pasif");

                // Düzenle moduna ham tipli değerleri kayıpsız aktarmak için Tag'e sakla
                DataGridViewRow eklenenSatir = dgvAbonelikler.Rows[satirIndex];
                eklenenSatir.Cells["colAylikUcret"].Tag = aylikUcret;
                eklenenSatir.Cells["colBaslangicTarihi"].Tag = baslangicTarihi;
                eklenenSatir.Cells["colBitisTarihi"].Tag = bitisTarihi;
                eklenenSatir.Cells["colAktifMi"].Tag = aktifMi;

                if (!aktifMi)
                {
                    dgvAbonelikler.Rows[satirIndex].DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                }
                else
                {
                    toplamAktifGider += aylikUcret;
                    if (kategoriToplamlari.ContainsKey(kategori))
                    {
                        kategoriToplamlari[kategori] += aylikUcret;
                    }
                    else
                    {
                        kategoriToplamlari[kategori] = aylikUcret;
                    }
                }
            }

            lblToplam.Text = $"Toplam Aylık Aktif Gider: {toplamAktifGider.ToString("N2", TurkceKultur)} TL";
            _sonKategoriToplamlari = kategoriToplamlari;
            PastaGrafigiCiz(_sonKategoriToplamlari);
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Veritabanı sorgusu sırasında SQL hatası oluştu (Kod {ex.Number}):\n\n{ex.Message}",
                "SQL Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Abonelikler yüklenirken beklenmeyen bir hata oluştu:\n\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (okuyucu != null)
            {
                if (!okuyucu.IsClosed)
                {
                    okuyucu.Close();
                }
                okuyucu.Dispose();
            }

            if (komut != null)
            {
                komut.Dispose();
            }

            if (baglanti != null)
            {
                if (baglanti.State != ConnectionState.Closed)
                {
                    baglanti.Close();
                }
                baglanti.Dispose();
            }

            Cursor = Cursors.Default;
        }
    }

    private void BtnYeniEkle_Click(object? sender, EventArgs e)
    {
        using AbonelikFormu form = new AbonelikFormu();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            AbonelikEkle(
                form.PlatformAdi,
                form.Kategori,
                form.AylikUcret,
                form.BaslangicTarihi,
                form.BitisTarihi,
                form.AktifMi);
        }
    }

    private void BtnDuzenle_Click(object? sender, EventArgs e)
    {
        if (dgvAbonelikler.SelectedRows.Count == 0)
        {
            MessageBox.Show(
                "Lütfen düzenlemek istediğiniz aboneliği listeden seçin.",
                "Seçim Yapılmadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DataGridViewRow seciliSatir = dgvAbonelikler.SelectedRows[0];
        if (!int.TryParse(seciliSatir.Cells["colId"].Value?.ToString(), out int seciliId))
        {
            MessageBox.Show(
                "Seçili satırın ID bilgisi okunamadı.",
                "Geçersiz Seçim",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        string platformAdi = seciliSatir.Cells["colPlatformAdi"].Value?.ToString() ?? string.Empty;
        string kategori = seciliSatir.Cells["colKategori"].Value?.ToString() ?? string.Empty;
        decimal aylikUcret = seciliSatir.Cells["colAylikUcret"].Tag is decimal u ? u : 0m;
        DateTime baslangicTarihi = seciliSatir.Cells["colBaslangicTarihi"].Tag is DateTime bas ? bas : DateTime.Today;
        DateTime bitisTarihi = seciliSatir.Cells["colBitisTarihi"].Tag is DateTime bit ? bit : DateTime.Today;
        bool aktifMi = seciliSatir.Cells["colAktifMi"].Tag is bool a && a;

        using AbonelikFormu form = new AbonelikFormu(platformAdi, kategori, aylikUcret, baslangicTarihi, bitisTarihi, aktifMi);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            AbonelikGuncelle(
                seciliId,
                form.PlatformAdi,
                form.Kategori,
                form.AylikUcret,
                form.BaslangicTarihi,
                form.BitisTarihi,
                form.AktifMi);
        }
    }

    private void AbonelikEkle(
        string platformAdi,
        string kategori,
        decimal aylikUcret,
        DateTime baslangicTarihi,
        DateTime bitisTarihi,
        bool aktifMi)
    {
        SqlConnection? baglanti = null;
        SqlCommand? komut = null;
        bool eklemeBasarili = false;

        try
        {
            Cursor = Cursors.WaitCursor;

            baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();

            const string eklemeSorgusu =
                "INSERT INTO dbo.Abonelikler (PlatformAdi, Kategori, AylikUcret, BaslangicTarihi, BitisTarihi, AktifMi) " +
                "VALUES (@PlatformAdi, @Kategori, @AylikUcret, @BaslangicTarihi, @BitisTarihi, @AktifMi);";

            komut = new SqlCommand(eklemeSorgusu, baglanti);
            komut.Parameters.Add("@PlatformAdi", SqlDbType.NVarChar, 100).Value = platformAdi;
            komut.Parameters.Add("@Kategori", SqlDbType.NVarChar, 50).Value = kategori;
            SqlParameter ucretParam = komut.Parameters.Add("@AylikUcret", SqlDbType.Decimal);
            ucretParam.Precision = 10;
            ucretParam.Scale = 2;
            ucretParam.Value = aylikUcret;
            komut.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangicTarihi.Date;
            komut.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitisTarihi.Date;
            komut.Parameters.Add("@AktifMi", SqlDbType.Bit).Value = aktifMi;

            int etkilenenSatir = komut.ExecuteNonQuery();
            if (etkilenenSatir > 0)
            {
                eklemeBasarili = true;
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Ekleme işlemi sırasında SQL hatası oluştu (Kod {ex.Number}):\n\n{ex.Message}",
                "SQL Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Abonelik eklenirken beklenmeyen bir hata oluştu:\n\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (komut != null)
            {
                komut.Dispose();
            }

            if (baglanti != null)
            {
                if (baglanti.State != ConnectionState.Closed)
                {
                    baglanti.Close();
                }
                baglanti.Dispose();
            }

            Cursor = Cursors.Default;
        }

        if (eklemeBasarili)
        {
            AbonelikleriYukle();
        }
    }

    private void AbonelikGuncelle(
        int id,
        string platformAdi,
        string kategori,
        decimal aylikUcret,
        DateTime baslangicTarihi,
        DateTime bitisTarihi,
        bool aktifMi)
    {
        SqlConnection? baglanti = null;
        SqlCommand? komut = null;
        bool guncellemeBasarili = false;

        try
        {
            Cursor = Cursors.WaitCursor;

            baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();

            const string guncellemeSorgusu =
                "UPDATE dbo.Abonelikler " +
                "SET PlatformAdi = @PlatformAdi, Kategori = @Kategori, AylikUcret = @AylikUcret, " +
                "BaslangicTarihi = @BaslangicTarihi, BitisTarihi = @BitisTarihi, AktifMi = @AktifMi " +
                "WHERE Id = @Id;";

            komut = new SqlCommand(guncellemeSorgusu, baglanti);
            komut.Parameters.Add("@PlatformAdi", SqlDbType.NVarChar, 100).Value = platformAdi;
            komut.Parameters.Add("@Kategori", SqlDbType.NVarChar, 50).Value = kategori;
            SqlParameter ucretParam = komut.Parameters.Add("@AylikUcret", SqlDbType.Decimal);
            ucretParam.Precision = 10;
            ucretParam.Scale = 2;
            ucretParam.Value = aylikUcret;
            komut.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangicTarihi.Date;
            komut.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitisTarihi.Date;
            komut.Parameters.Add("@AktifMi", SqlDbType.Bit).Value = aktifMi;
            komut.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            int etkilenenSatir = komut.ExecuteNonQuery();
            if (etkilenenSatir > 0)
            {
                guncellemeBasarili = true;
            }
            else
            {
                MessageBox.Show(
                    "Güncellenecek kayıt veritabanında bulunamadı.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Güncelleme işlemi sırasında SQL hatası oluştu (Kod {ex.Number}):\n\n{ex.Message}",
                "SQL Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Abonelik güncellenirken beklenmeyen bir hata oluştu:\n\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (komut != null)
            {
                komut.Dispose();
            }

            if (baglanti != null)
            {
                if (baglanti.State != ConnectionState.Closed)
                {
                    baglanti.Close();
                }
                baglanti.Dispose();
            }

            Cursor = Cursors.Default;
        }

        if (guncellemeBasarili)
        {
            AbonelikleriYukle();
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        if (dgvAbonelikler.SelectedRows.Count == 0)
        {
            MessageBox.Show(
                "Lütfen silmek istediğiniz aboneliği listeden seçin.",
                "Seçim Yapılmadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DataGridViewRow seciliSatir = dgvAbonelikler.SelectedRows[0];
        if (!int.TryParse(seciliSatir.Cells["colId"].Value?.ToString(), out int seciliId))
        {
            MessageBox.Show(
                "Seçili satırın ID bilgisi okunamadı.",
                "Geçersiz Seçim",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        string platformAdi = seciliSatir.Cells["colPlatformAdi"].Value?.ToString() ?? "Seçili abonelik";
        DialogResult onay = MessageBox.Show(
            $"'{platformAdi}' aboneliğini kalıcı olarak silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        SeciliAboneligiSil(seciliId);
    }

    private void SeciliAboneligiSil(int id)
    {
        SqlConnection? baglanti = null;
        SqlCommand? komut = null;
        bool silmeBasarili = false;

        try
        {
            Cursor = Cursors.WaitCursor;

            baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();

            const string silmeSorgusu = "DELETE FROM dbo.Abonelikler WHERE Id = @Id;";
            komut = new SqlCommand(silmeSorgusu, baglanti);
            komut.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            int etkilenenSatir = komut.ExecuteNonQuery();
            if (etkilenenSatir > 0)
            {
                silmeBasarili = true;
            }
            else
            {
                MessageBox.Show(
                    "Silinecek kayıt veritabanında bulunamadı.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Silme işlemi sırasında SQL hatası oluştu (Kod {ex.Number}):\n\n{ex.Message}",
                "SQL Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Abonelik silinirken beklenmeyen bir hata oluştu:\n\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (komut != null)
            {
                komut.Dispose();
            }

            if (baglanti != null)
            {
                if (baglanti.State != ConnectionState.Closed)
                {
                    baglanti.Close();
                }
                baglanti.Dispose();
            }

            Cursor = Cursors.Default;
        }

        if (silmeBasarili)
        {
            AbonelikleriYukle();
        }
    }

    private void PastaGrafigiCiz(Dictionary<string, decimal> kategoriToplamlari)
    {
        int genislik = picGrafik.ClientSize.Width;
        int yukseklik = picGrafik.ClientSize.Height;
        if (genislik < 50 || yukseklik < 50)
        {
            return;
        }

        Bitmap bmp = new Bitmap(genislik, yukseklik);
        try
        {
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            decimal genelToplam = 0m;
            foreach (decimal tutar in kategoriToplamlari.Values)
            {
                genelToplam += tutar;
            }

            if (kategoriToplamlari.Count == 0 || genelToplam <= 0m)
            {
                using Font bosFont = new Font("Segoe UI", 10f, FontStyle.Regular);
                using SolidBrush bosFirca = new SolidBrush(Color.FromArgb(100, 116, 139));
                using StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(
                    "Görüntülenecek aktif abonelik\nverisi bulunamadı.",
                    bosFont,
                    bosFirca,
                    new RectangleF(16, 16, genislik - 32, yukseklik - 32),
                    format);
            }
            else
            {
                // Pasta alanını ve sağdaki açıklama (legend) alanını dinamik hesapla
                int pastaCap = Math.Min(Math.Max(140, (int)(genislik * 0.46)), yukseklik - 56);
                int pastaX = 16;
                int pastaY = Math.Max(20, (yukseklik - pastaCap) / 2);
                Rectangle pastaAlani = new Rectangle(pastaX, pastaY, pastaCap, pastaCap);

                List<KeyValuePair<string, decimal>> veriler = new List<KeyValuePair<string, decimal>>(kategoriToplamlari);
                veriler.Sort((a, b) => b.Value.CompareTo(a.Value));

                float baslangicAcisi = -90f;
                using Pen ayiriciKalem = new Pen(Color.White, 2f);

                for (int i = 0; i < veriler.Count; i++)
                {
                    float oran = (float)(veriler[i].Value / genelToplam);
                    float dilimAcisi = (i == veriler.Count - 1)
                        ? 270f - baslangicAcisi
                        : oran * 360f;

                    Color dilimRengi = KategoriRengiGetir(veriler[i].Key, i);
                    using SolidBrush dilimFircasi = new SolidBrush(dilimRengi);

                    g.FillPie(dilimFircasi, pastaAlani, baslangicAcisi, dilimAcisi);
                    if (veriler.Count > 1)
                    {
                        g.DrawPie(ayiriciKalem, pastaAlani, baslangicAcisi, dilimAcisi);
                    }

                    baslangicAcisi += dilimAcisi;
                }

                // Pasta dış çerçevesi
                using Pen disCerceve = new Pen(Color.FromArgb(226, 232, 240), 1f);
                g.DrawEllipse(disCerceve, pastaAlani);

                // Sağdaki renkli açıklamalar (legend)
                int legendX = pastaX + pastaCap + 18;
                int legendSatirYukseklik = 42;
                int toplamLegendYukseklik = veriler.Count * legendSatirYukseklik;
                int legendY = Math.Max(20, (yukseklik - toplamLegendYukseklik) / 2);
                int legendGenislik = Math.Max(80, genislik - legendX - 10);

                using Font baslikFont = new Font("Segoe UI", 9f, FontStyle.Bold);
                using Font detayFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
                using SolidBrush metinFirca = new SolidBrush(Color.FromArgb(30, 41, 59));
                using SolidBrush detayFirca = new SolidBrush(Color.FromArgb(100, 116, 139));
                using Pen kutuCerceve = new Pen(Color.FromArgb(203, 213, 225), 1f);
                using StringFormat tekSatirFormat = new StringFormat { Trimming = StringTrimming.EllipsisCharacter };

                for (int i = 0; i < veriler.Count; i++)
                {
                    int satirY = legendY + (i * legendSatirYukseklik);
                    Color dilimRengi = KategoriRengiGetir(veriler[i].Key, i);
                    decimal yuzde = (veriler[i].Value / genelToplam) * 100m;

                    using SolidBrush kutuFirca = new SolidBrush(dilimRengi);
                    Rectangle renkKutusu = new Rectangle(legendX, satirY + 4, 14, 14);
                    g.FillRectangle(kutuFirca, renkKutusu);
                    g.DrawRectangle(kutuCerceve, renkKutusu);

                    g.DrawString(
                        veriler[i].Key,
                        baslikFont,
                        metinFirca,
                        new RectangleF(legendX + 20, satirY, legendGenislik - 20, 18),
                        tekSatirFormat);

                    string altBilgi = $"{veriler[i].Value.ToString("N2", TurkceKultur)} TL (%{yuzde.ToString("N1", TurkceKultur)})";
                    g.DrawString(
                        altBilgi,
                        detayFont,
                        detayFirca,
                        new RectangleF(legendX + 20, satirY + 18, legendGenislik - 20, 18),
                        tekSatirFormat);
                }
            }

            Image? eskiResim = picGrafik.Image;
            picGrafik.Image = bmp;
            eskiResim?.Dispose();
        }
        catch
        {
            bmp.Dispose();
            throw;
        }
    }

    private static Color KategoriRengiGetir(string kategori, int indeks)
    {
        if (KategoriRenkleri.TryGetValue(kategori, out Color renk))
        {
            return renk;
        }

        return YedekRenkler[indeks % YedekRenkler.Length];
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (picGrafik != null && picGrafik.Image != null)
            {
                picGrafik.Image.Dispose();
                picGrafik.Image = null;
            }
        }

        base.Dispose(disposing);
    }
}

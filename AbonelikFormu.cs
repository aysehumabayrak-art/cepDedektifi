using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CepDedektifi;

public class AbonelikFormu : Form
{
    private static readonly CultureInfo TurkceKultur = CultureInfo.GetCultureInfo("tr-TR");

    private TextBox txtPlatformAdi = null!;
    private ComboBox cmbKategori = null!;
    private TextBox txtAylikUcret = null!;
    private DateTimePicker dtpBaslangicTarihi = null!;
    private DateTimePicker dtpBitisTarihi = null!;
    private CheckBox chkAktifMi = null!;
    private Button btnKaydet = null!;
    private Button btnIptal = null!;

    public string PlatformAdi { get; private set; } = string.Empty;
    public string Kategori { get; private set; } = string.Empty;
    public decimal AylikUcret { get; private set; }
    public DateTime BaslangicTarihi { get; private set; }
    public DateTime BitisTarihi { get; private set; }
    public bool AktifMi { get; private set; }

    // Yeni Ekle modu
    public AbonelikFormu()
    {
        ArayuzuOlustur();
        Text = "Yeni Abonelik Ekle";
        cmbKategori.SelectedIndex = 0;
        dtpBaslangicTarihi.Value = DateTime.Today;
        dtpBitisTarihi.Value = DateTime.Today.AddMonths(1);
        chkAktifMi.Checked = true;
    }

    // Düzenle modu
    public AbonelikFormu(
        string platformAdi,
        string kategori,
        decimal aylikUcret,
        DateTime baslangicTarihi,
        DateTime bitisTarihi,
        bool aktifMi) : this()
    {
        Text = "Aboneliği Düzenle";
        txtPlatformAdi.Text = platformAdi;

        int kategoriIndeksi = cmbKategori.Items.IndexOf(kategori);
        if (kategoriIndeksi >= 0)
        {
            cmbKategori.SelectedIndex = kategoriIndeksi;
        }
        else if (!string.IsNullOrWhiteSpace(kategori))
        {
            cmbKategori.Items.Add(kategori);
            cmbKategori.SelectedItem = kategori;
        }

        txtAylikUcret.Text = aylikUcret.ToString("0.00", TurkceKultur);
        dtpBaslangicTarihi.Value = TarihiSinirla(baslangicTarihi.Date, dtpBaslangicTarihi);
        dtpBitisTarihi.Value = TarihiSinirla(bitisTarihi.Date, dtpBitisTarihi);
        chkAktifMi.Checked = aktifMi;
    }

    private static DateTime TarihiSinirla(DateTime tarih, DateTimePicker secici)
    {
        if (tarih < secici.MinDate)
        {
            return secici.MinDate;
        }

        if (tarih > secici.MaxDate)
        {
            return secici.MaxDate;
        }

        return tarih;
    }

    private void ArayuzuOlustur()
    {
        Size = new Size(430, 405);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        int etiketX = 28;
        int girdiX = 160;
        int girdiGenislik = 225;
        int y = 26;
        int satirAraligi = 46;

        Label lblPlatformAdi = new Label
        {
            Text = "Platform Adı:",
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Location = new Point(etiketX, y + 4)
        };
        txtPlatformAdi = new TextBox
        {
            Location = new Point(girdiX, y),
            Width = girdiGenislik,
            MaxLength = 100
        };

        y += satirAraligi;
        Label lblKategori = new Label
        {
            Text = "Kategori:",
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Location = new Point(etiketX, y + 4)
        };
        cmbKategori = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(girdiX, y),
            Width = girdiGenislik
        };
        cmbKategori.Items.AddRange(new object[]
        {
            "Eğlence",
            "Müzik",
            "Bulut Depolama",
            "Sağlık ve Spor",
            "Eğitim"
        });

        y += satirAraligi;
        Label lblAylikUcret = new Label
        {
            Text = "Aylık Ücret (TL):",
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Location = new Point(etiketX, y + 4)
        };
        txtAylikUcret = new TextBox
        {
            Location = new Point(girdiX, y),
            Width = girdiGenislik
        };

        y += satirAraligi;
        Label lblBaslangicTarihi = new Label
        {
            Text = "Başlangıç Tarihi:",
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Location = new Point(etiketX, y + 4)
        };
        dtpBaslangicTarihi = new DateTimePicker
        {
            Location = new Point(girdiX, y),
            Width = girdiGenislik,
            Format = DateTimePickerFormat.Short
        };

        y += satirAraligi;
        Label lblBitisTarihi = new Label
        {
            Text = "Bitiş Tarihi:",
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Location = new Point(etiketX, y + 4)
        };
        dtpBitisTarihi = new DateTimePicker
        {
            Location = new Point(girdiX, y),
            Width = girdiGenislik,
            Format = DateTimePickerFormat.Short
        };

        y += satirAraligi - 2;
        chkAktifMi = new CheckBox
        {
            Text = "Abonelik Aktif",
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Location = new Point(girdiX, y)
        };

        y += 46;
        btnKaydet = new Button
        {
            Text = "Kaydet",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(girdiX, y),
            Size = new Size(106, 36),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += BtnKaydet_Click;

        btnIptal = new Button
        {
            Text = "İptal",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
            BackColor = Color.FromArgb(226, 232, 240),
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(girdiX + 119, y),
            Size = new Size(106, 36),
            DialogResult = DialogResult.Cancel,
            Cursor = Cursors.Hand
        };
        btnIptal.FlatAppearance.BorderSize = 0;

        Controls.Add(lblPlatformAdi);
        Controls.Add(txtPlatformAdi);
        Controls.Add(lblKategori);
        Controls.Add(cmbKategori);
        Controls.Add(lblAylikUcret);
        Controls.Add(txtAylikUcret);
        Controls.Add(lblBaslangicTarihi);
        Controls.Add(dtpBaslangicTarihi);
        Controls.Add(lblBitisTarihi);
        Controls.Add(dtpBitisTarihi);
        Controls.Add(chkAktifMi);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);

        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        string platformAdi = txtPlatformAdi.Text.Trim();
        if (string.IsNullOrWhiteSpace(platformAdi))
        {
            MessageBox.Show(
                "Lütfen platform adını girin.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtPlatformAdi.Focus();
            return;
        }

        string? kategori = cmbKategori.SelectedItem?.ToString();
        if (cmbKategori.SelectedIndex < 0 || string.IsNullOrWhiteSpace(kategori))
        {
            MessageBox.Show(
                "Lütfen bir kategori seçin.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            cmbKategori.Focus();
            return;
        }

        string ucretMetni = txtAylikUcret.Text.Trim();
        if (string.IsNullOrWhiteSpace(ucretMetni))
        {
            MessageBox.Show(
                "Lütfen aylık ücret bilgisini girin.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtAylikUcret.Focus();
            return;
        }

        if (!UcretiCozumle(ucretMetni, out decimal aylikUcret) || aylikUcret < 0m)
        {
            MessageBox.Show(
                "Lütfen geçerli ve negatif olmayan bir aylık ücret girin.",
                "Geçersiz Tutar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtAylikUcret.Focus();
            txtAylikUcret.SelectAll();
            return;
        }

        if (aylikUcret > 99999999.99m)
        {
            MessageBox.Show(
                "Girilen tutar izin verilen sınırı (99.999.999,99 TL) aşıyor.",
                "Geçersiz Tutar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtAylikUcret.Focus();
            txtAylikUcret.SelectAll();
            return;
        }

        DateTime baslangicTarihi = dtpBaslangicTarihi.Value.Date;
        DateTime bitisTarihi = dtpBitisTarihi.Value.Date;
        if (bitisTarihi < baslangicTarihi)
        {
            MessageBox.Show(
                "Bitiş tarihi, başlangıç tarihinden önce olamaz.",
                "Geçersiz Tarih Aralığı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            dtpBitisTarihi.Focus();
            return;
        }

        PlatformAdi = platformAdi;
        Kategori = kategori;
        AylikUcret = decimal.Round(aylikUcret, 2);
        BaslangicTarihi = baslangicTarihi;
        BitisTarihi = bitisTarihi;
        AktifMi = chkAktifMi.Checked;

        DialogResult = DialogResult.OK;
    }

    private static bool UcretiCozumle(string metin, out decimal ucret)
    {
        // Kullanıcı hem "199,90" (tr-TR) hem "199.90" yazabilir; "1.200" ise binlik ayracı olarak yorumlanır.
        if (metin.Contains(',') && metin.Contains('.'))
        {
            return decimal.TryParse(metin, NumberStyles.Number, TurkceKultur, out ucret);
        }

        if (metin.Contains(','))
        {
            return decimal.TryParse(metin, NumberStyles.Number, TurkceKultur, out ucret);
        }

        if (metin.Contains('.'))
        {
            int noktaIndeksi = metin.LastIndexOf('.');
            int sonrasindakiUzunluk = metin.Length - noktaIndeksi - 1;
            int noktaSayisi = metin.Split('.').Length - 1;

            if (noktaSayisi == 1 && (sonrasindakiUzunluk == 1 || sonrasindakiUzunluk == 2))
            {
                return decimal.TryParse(metin, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out ucret);
            }

            return decimal.TryParse(metin, NumberStyles.Number, TurkceKultur, out ucret);
        }

        return decimal.TryParse(metin, NumberStyles.Integer | NumberStyles.AllowLeadingSign, TurkceKultur, out ucret);
    }
}

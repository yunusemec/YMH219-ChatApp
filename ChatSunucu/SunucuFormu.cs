using System.Net.Sockets;
using ChatOrtak;
using ChatSunucu.Ag;

namespace ChatSunucu;

/// <summary>
/// Sunucunun ana penceresi. Ağ işleri <see cref="SunucuMotoru"/> sınıfındadır;
/// bu form yalnızca arayüzü yönetir.
/// </summary>
public partial class SunucuFormu : Form
{
    private readonly SunucuMotoru _motor = new();

    public SunucuFormu()
    {
        InitializeComponent();
        OlaylariBagla();
        DurumuYansit();
    }

    /// <summary>
    /// Bölücünün yerini pencere ölçüldükten sonra ayarlar.
    /// (Tasarımda verilen değer, form boyutlanırken geçersiz kalabiliyor.)
    /// </summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        int hedef = (int)(bolucu.Height * 0.42);
        bolucu.SplitterDistance = Math.Clamp(hedef, bolucu.Panel1MinSize + 10, bolucu.Height - bolucu.Panel2MinSize - 10);
    }

    private void OlaylariBagla()
    {
        btnBaslat.Click += BtnBaslat_Click;
        btnDurdur.Click += BtnDurdur_Click;
        btnDuyuruGonder.Click += BtnDuyuruGonder_Click;
        txtDuyuru.KeyDown += TxtDuyuru_KeyDown;
        FormClosing += SunucuFormu_FormClosing;

        _motor.Gunluk += Motor_Gunluk;
        _motor.IstemcilerDegisti += Motor_IstemcilerDegisti;
        _motor.MesajIsledi += Motor_MesajIsledi;
        _motor.DurumDegisti += (_, _) => GuvenliCalistir(DurumuYansit);
    }

    // ----------------------- Düğmeler -----------------------

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            _motor.Baslat((int)numPort.Value);
        }
        catch (SocketException hata)
        {
            HataGoster(
                $"Sunucu {numPort.Value} portunda başlatılamadı. Port başka bir uygulama tarafından kullanılıyor olabilir.",
                hata);
        }
        catch (Exception hata)
        {
            HataGoster("Sunucu başlatılırken beklenmeyen bir hata oluştu.", hata);
        }
    }

    private async void BtnDurdur_Click(object? sender, EventArgs e)
    {
        try
        {
            await _motor.DurdurAsync();
        }
        catch (Exception hata)
        {
            HataGoster("Sunucu durdurulurken bir hata oluştu.", hata);
        }
    }

    private async void BtnDuyuruGonder_Click(object? sender, EventArgs e)
    {
        await DuyuruGonderAsync();
    }

    private async void TxtDuyuru_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
        await DuyuruGonderAsync();
    }

    /// <summary>Duyuru kutusundaki metni odaya sistem mesajı olarak gönderir.</summary>
    private async Task DuyuruGonderAsync()
    {
        string metin = txtDuyuru.Text.Trim();
        if (metin.Length == 0)
        {
            return;
        }

        if (!_motor.Calisiyor)
        {
            MessageBox.Show(
                "Duyuru göndermek için önce sunucuyu başlatın.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            await _motor.DuyuruYapAsync(metin);
            txtDuyuru.Clear();
        }
        catch (Exception hata)
        {
            HataGoster("Duyuru gönderilemedi.", hata);
        }
    }

    /// <summary>Pencere kapanırken sunucu düzgünce durdurulur.</summary>
    private async void SunucuFormu_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_motor.Calisiyor)
        {
            return;
        }

        // Kapanışı erteleyip bağlantıları düzgün kapatalım.
        e.Cancel = true;
        await _motor.DurdurAsync();
        FormClosing -= SunucuFormu_FormClosing;
        Close();
    }

    // ----------------------- Motor olayları -----------------------
    // Bu olaylar arka plan görevlerinden gelir; arayüz güncellemeleri
    // Invoke ile UI iş parçacığına taşınmalıdır.

    private void Motor_Gunluk(object? sender, string satir)
    {
        GuvenliCalistir(() => GunlugeEkle(satir));
    }

    private void Motor_MesajIsledi(object? sender, Mesaj mesaj)
    {
        // Mesaj.ToString() zaten zaman damgasını içerir.
        GuvenliCalistir(() => GunlugeEkle(mesaj.ToString()));
    }

    private void Motor_IstemcilerDegisti(object? sender, IReadOnlyList<BagliIstemci> istemciler)
    {
        GuvenliCalistir(() => IstemcileriYansit(istemciler));
    }

    /// <summary>
    /// Verilen işi arayüz iş parçacığında çalıştırır.
    /// Ağ olayları farklı bir thread'den geldiği için gereklidir.
    /// </summary>
    private void GuvenliCalistir(Action islem)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(islem);
            }
            catch (ObjectDisposedException)
            {
                // Form kapanmış olabilir.
            }

            return;
        }

        islem();
    }

    // ----------------------- Arayüz -----------------------

    private void GunlugeEkle(string satir)
    {
        lstGunluk.Items.Add(satir);
        lstGunluk.TopIndex = lstGunluk.Items.Count - 1;

        // Günlük sonsuza kadar büyümesin.
        if (lstGunluk.Items.Count > 1000)
        {
            lstGunluk.Items.RemoveAt(0);
        }
    }

    private void IstemcileriYansit(IReadOnlyList<BagliIstemci> istemciler)
    {
        lstIstemciler.BeginUpdate();
        try
        {
            lstIstemciler.Items.Clear();
            foreach (BagliIstemci istemci in istemciler.Where(i => i.OdayaKatildi).OrderBy(i => i.KullaniciAdi))
            {
                var satir = new ListViewItem(istemci.KullaniciAdi);
                satir.SubItems.Add(istemci.Adres);
                satir.SubItems.Add(istemci.BaglanmaZamani.ToString("HH:mm:ss"));
                lstIstemciler.Items.Add(satir);
            }
        }
        finally
        {
            lstIstemciler.EndUpdate();
        }

        istemciEtiketi.Text = $"Bağlı istemci: {lstIstemciler.Items.Count}";
    }

    /// <summary>Sunucunun çalışıp çalışmadığını göstergelere yansıtır.</summary>
    private void DurumuYansit()
    {
        if (_motor.Calisiyor)
        {
            lblSunucuDurumu.Text = $"ÇALIŞIYOR : {_motor.Port}";
            lblSunucuDurumu.BackColor = Color.FromArgb(46, 160, 67);
            lblSunucuDurumu.ForeColor = Color.White;
            durumEtiketi.Text = $"Sunucu {_motor.Port} portunda dinliyor.";
        }
        else
        {
            lblSunucuDurumu.Text = "DURDURULDU";
            lblSunucuDurumu.BackColor = Color.Gainsboro;
            lblSunucuDurumu.ForeColor = Color.FromArgb(70, 70, 70);
            durumEtiketi.Text = "Sunucu durduruldu.";
        }

        btnBaslat.Enabled = !_motor.Calisiyor;
        btnDurdur.Enabled = _motor.Calisiyor;
        numPort.Enabled = !_motor.Calisiyor;
        istemciEtiketi.Text = $"Bağlı istemci: {_motor.IstemciSayisi}";
    }

    private void HataGoster(string mesaj, Exception hata)
    {
        GunlugeEkle($"[{DateTime.Now:HH:mm:ss}] HATA: {mesaj} ({hata.Message})");
        MessageBox.Show(
            $"{mesaj}\n\nTeknik ayrıntı: {hata.Message}",
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}

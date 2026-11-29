using System.Net.Sockets;
using System.Text;
using ChatIstemci.Ag;
using ChatOrtak;

namespace ChatIstemci;

/// <summary>
/// İstemcinin ana penceresi. Ağ işleri <see cref="IstemciMotoru"/> sınıfındadır;
/// bu form yalnızca arayüzü ve kullanıcı girdisini yönetir.
/// </summary>
public partial class IstemciFormu : Form
{
    private readonly IstemciMotoru _motor = new();

    public IstemciFormu()
    {
        InitializeComponent();
        OlaylariBagla();
        DurumuYansit();
    }

    private void OlaylariBagla()
    {
        btnBaglan.Click += BtnBaglan_Click;
        btnKes.Click += BtnKes_Click;
        btnGonder.Click += BtnGonder_Click;
        btnGecmisiKaydet.Click += BtnGecmisiKaydet_Click;
        txtMesaj.KeyDown += TxtMesaj_KeyDown;
        txtKullanici.KeyDown += TxtKullanici_KeyDown;
        lstMesajlar.DrawItem += LstMesajlar_DrawItem;
        FormClosing += IstemciFormu_FormClosing;

        _motor.MesajAlindi += Motor_MesajAlindi;
        _motor.BaglantiKesildi += Motor_BaglantiKesildi;
        _motor.DurumDegisti += (_, _) => GuvenliCalistir(DurumuYansit);
    }

    // ----------------------- Bağlantı -----------------------

    private async void BtnBaglan_Click(object? sender, EventArgs e)
    {
        await BaglanAsync();
    }

    private async void TxtKullanici_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || _motor.Bagli)
        {
            return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
        await BaglanAsync();
    }

    /// <summary>Girilen bilgilerle sunucuya bağlanır, hataları kullanıcıya bildirir.</summary>
    private async Task BaglanAsync()
    {
        string adres = txtSunucu.Text.Trim();
        string kullanici = txtKullanici.Text.Trim();

        if (adres.Length == 0)
        {
            Uyar("Sunucu adresi boş olamaz.");
            txtSunucu.Focus();
            return;
        }

        if (!Protokol.KullaniciAdiGecerliMi(kullanici, out string hataMetni))
        {
            Uyar(hataMetni);
            txtKullanici.Focus();
            return;
        }

        btnBaglan.Enabled = false;
        DurumYaz($"{adres}:{numPort.Value} adresine bağlanılıyor...");

        try
        {
            await _motor.BaglanAsync(adres, (int)numPort.Value, kullanici);
            SistemSatiriEkle($"{adres}:{numPort.Value} adresine bağlanıldı.");
            txtMesaj.Focus();
        }
        catch (OperationCanceledException)
        {
            HataGoster("Sunucuya zamanında ulaşılamadı. Sunucu çalışıyor mu, adres ve port doğru mu kontrol edin.");
        }
        catch (SocketException hata)
        {
            HataGoster(
                "Sunucuya bağlanılamadı. Sunucu kapalı olabilir veya adres/port yanlış olabilir."
                + $"\n\nTeknik ayrıntı: {hata.Message}");
        }
        catch (Exception hata)
        {
            HataGoster($"Beklenmeyen bir bağlantı hatası oluştu.\n\n{hata.Message}");
        }
        finally
        {
            DurumuYansit();
        }
    }

    private async void BtnKes_Click(object? sender, EventArgs e)
    {
        await _motor.BaglantiyiKesAsync();
    }

    private async void IstemciFormu_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_motor.Bagli)
        {
            return;
        }

        e.Cancel = true;
        await _motor.BaglantiyiKesAsync();
        FormClosing -= IstemciFormu_FormClosing;
        Close();
    }

    // ----------------------- Mesaj gönderme -----------------------

    private async void BtnGonder_Click(object? sender, EventArgs e)
    {
        await MesajGonderAsync();
    }

    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
        await MesajGonderAsync();
    }

    /// <summary>
    /// Kutudaki metni gönderir. Metin "/ozel kullanici mesaj" biçimindeyse
    /// özel mesaj olarak iletilir.
    /// </summary>
    private async Task MesajGonderAsync()
    {
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            return;
        }

        if (!_motor.Bagli)
        {
            Uyar("Mesaj göndermek için önce sunucuya bağlanın.");
            return;
        }

        bool gonderildi;
        if (metin.StartsWith(Protokol.OzelKomut, StringComparison.OrdinalIgnoreCase))
        {
            if (!Protokol.OzelKomutuCoz(metin, out string hedef, out string ozelMetin))
            {
                SistemSatiriEkle($"Özel mesaj biçimi: {Protokol.OzelKomut} kullanici mesaj");
                return;
            }

            gonderildi = await _motor.OzelGonderAsync(hedef, ozelMetin);
        }
        else
        {
            gonderildi = await _motor.MetinGonderAsync(metin);
        }

        if (gonderildi)
        {
            txtMesaj.Clear();
        }
        else
        {
            SistemSatiriEkle("Mesaj gönderilemedi.");
        }

        txtMesaj.Focus();
    }

    // ----------------------- Motor olayları -----------------------

    private void Motor_MesajAlindi(object? sender, Mesaj mesaj)
    {
        GuvenliCalistir(() => MesajiIsle(mesaj));
    }

    private void Motor_BaglantiKesildi(object? sender, string aciklama)
    {
        GuvenliCalistir(() =>
        {
            SistemSatiriEkle(aciklama);
            lstKullanicilar.Items.Clear();
            DurumuYansit();
        });
    }

    /// <summary>Gelen mesajı türüne göre listeye veya kullanıcı paneline yansıtır.</summary>
    private void MesajiIsle(Mesaj mesaj)
    {
        if (mesaj.Tur == MesajTuru.KullaniciListesi)
        {
            KullanicilariYansit(Protokol.KullanicilariAyir(mesaj.Metin));
            return;
        }

        SatirEkle(mesaj);

        if (mesaj.Tur == MesajTuru.Hata)
        {
            DurumYaz(mesaj.Metin);
        }
    }

    /// <summary>
    /// Verilen işi arayüz iş parçacığında çalıştırır.
    /// Ağ olayları arka plan görevinden geldiği için zorunludur.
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

    private void SatirEkle(Mesaj mesaj)
    {
        lstMesajlar.Items.Add(mesaj);
        lstMesajlar.TopIndex = lstMesajlar.Items.Count - 1;
        sayiEtiketi.Text = $"Mesaj: {lstMesajlar.Items.Count}";
        YatayGenisligiAyarla(mesaj.ToString());
    }

    /// <summary>
    /// Uzun mesajların kesilmemesi için listenin yatay kaydırma genişliğini büyütür.
    /// Sahibi çizen (owner-draw) listelerde bu değer kendiliğinden hesaplanmaz.
    /// </summary>
    private void YatayGenisligiAyarla(string metin)
    {
        using Graphics g = lstMesajlar.CreateGraphics();
        int genislik = (int)g.MeasureString(metin, lstMesajlar.Font).Width + 12;
        if (genislik > lstMesajlar.HorizontalExtent)
        {
            lstMesajlar.HorizontalExtent = genislik;
        }
    }

    private void SistemSatiriEkle(string metin)
    {
        SatirEkle(new Mesaj(MesajTuru.Sistem, Protokol.SunucuAdi, metin));
    }

    private void KullanicilariYansit(IReadOnlyList<string> kullanicilar)
    {
        lstKullanicilar.BeginUpdate();
        try
        {
            lstKullanicilar.Items.Clear();
            foreach (string ad in kullanicilar)
            {
                lstKullanicilar.Items.Add(
                    string.Equals(ad, _motor.KullaniciAdi, StringComparison.OrdinalIgnoreCase) ? $"{ad}  (siz)" : ad);
            }
        }
        finally
        {
            lstKullanicilar.EndUpdate();
        }

        grpKullanicilar.Text = $"Odadakiler ({lstKullanicilar.Items.Count})";
    }

    /// <summary>Mesaj satırlarını türüne göre renklendirerek çizer.</summary>
    private void LstMesajlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0)
        {
            return;
        }

        e.DrawBackground();

        Color renk = Color.FromArgb(33, 37, 41);
        string metin = lstMesajlar.Items[e.Index]?.ToString() ?? string.Empty;

        if (lstMesajlar.Items[e.Index] is Mesaj mesaj)
        {
            renk = mesaj.Tur switch
            {
                MesajTuru.Sistem => Color.FromArgb(21, 101, 192),
                MesajTuru.Hata => Color.FromArgb(183, 28, 28),
                MesajTuru.Ozel => Color.FromArgb(106, 27, 154),
                MesajTuru.Katilim => Color.FromArgb(27, 94, 32),
                MesajTuru.Ayrilma => Color.FromArgb(120, 83, 10),
                _ => Color.FromArgb(33, 37, 41)
            };
        }

        if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
        {
            renk = Color.White;
        }

        using var firca = new SolidBrush(renk);
        e.Graphics.DrawString(metin, e.Font ?? lstMesajlar.Font, firca, e.Bounds.X + 2, e.Bounds.Y + 2);
        e.DrawFocusRectangle();
    }

    /// <summary>Bağlantı durumunu göstergelere yansıtır.</summary>
    private void DurumuYansit()
    {
        if (_motor.Bagli)
        {
            lblBaglantiDurumu.Text = "BAĞLI";
            lblBaglantiDurumu.BackColor = Color.FromArgb(46, 160, 67);
            lblBaglantiDurumu.ForeColor = Color.White;
            durumEtiketi.Text = $"{_motor.SunucuAdresi} sunucusuna '{_motor.KullaniciAdi}' olarak bağlısınız.";
            Text = $"YMH219 - Sohbet İstemcisi — {_motor.KullaniciAdi}";
        }
        else
        {
            lblBaglantiDurumu.Text = "BAĞLI DEĞİL";
            lblBaglantiDurumu.BackColor = Color.Gainsboro;
            lblBaglantiDurumu.ForeColor = Color.FromArgb(70, 70, 70);
            durumEtiketi.Text = "Bağlanmak için sunucu bilgilerini girin.";
            Text = "YMH219 - Sohbet İstemcisi";
        }

        btnBaglan.Enabled = !_motor.Bagli;
        btnKes.Enabled = _motor.Bagli;
        btnGonder.Enabled = _motor.Bagli;
        txtMesaj.Enabled = _motor.Bagli;
        txtSunucu.Enabled = !_motor.Bagli;
        numPort.Enabled = !_motor.Bagli;
        txtKullanici.Enabled = !_motor.Bagli;
    }

    private void DurumYaz(string metin)
    {
        durumEtiketi.Text = metin;
    }

    private void Uyar(string metin)
    {
        MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void HataGoster(string metin)
    {
        SistemSatiriEkle(metin);
        MessageBox.Show(metin, "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // ----------------------- Geçmişi kaydetme -----------------------

    /// <summary>Sohbet geçmişini bir metin dosyasına yazar.</summary>
    private void BtnGecmisiKaydet_Click(object? sender, EventArgs e)
    {
        if (lstMesajlar.Items.Count == 0)
        {
            Uyar("Kaydedilecek mesaj yok.");
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = "Sohbet geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
            FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmmss}.txt",
            AddExtension = true,
            DefaultExt = "txt",
            OverwritePrompt = true
        };

        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var yazi = new StringBuilder();
            yazi.AppendLine("YMH219 - Sohbet Geçmişi");
            yazi.AppendLine($"Kullanıcı : {(_motor.KullaniciAdi.Length == 0 ? "-" : _motor.KullaniciAdi)}");
            yazi.AppendLine($"Kaydedilme: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazi.AppendLine(new string('-', 60));

            foreach (object? satir in lstMesajlar.Items)
            {
                yazi.AppendLine(satir?.ToString());
            }

            File.WriteAllText(pencere.FileName, yazi.ToString(), Encoding.UTF8);
            DurumYaz($"Sohbet geçmişi kaydedildi: {pencere.FileName}");
            MessageBox.Show(
                $"{lstMesajlar.Items.Count} satır kaydedildi.\n\n{pencere.FileName}",
                "Kaydetme tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException hata)
        {
            HataGoster($"Bu konuma yazma izniniz yok.\n\n{hata.Message}");
        }
        catch (IOException hata)
        {
            HataGoster($"Dosya yazılamadı.\n\n{hata.Message}");
        }
    }
}

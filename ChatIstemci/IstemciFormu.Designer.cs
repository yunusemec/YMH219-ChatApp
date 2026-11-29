namespace ChatIstemci;

partial class IstemciFormu
{
    private System.ComponentModel.IContainer components = null!;

    private Panel ustPanel = null!;
    private Label lblSunucu = null!;
    private TextBox txtSunucu = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblKullanici = null!;
    private TextBox txtKullanici = null!;
    private Button btnBaglan = null!;
    private Button btnKes = null!;
    private Label lblBaglantiDurumu = null!;

    private Panel icerikPanel = null!;
    private ListBox lstMesajlar = null!;
    private GroupBox grpKullanicilar = null!;
    private ListBox lstKullanicilar = null!;

    private Panel altPanel = null!;
    private TextBox txtMesaj = null!;
    private Button btnGonder = null!;
    private Button btnGecmisiKaydet = null!;

    private StatusStrip durumSeridi = null!;
    private ToolStripStatusLabel durumEtiketi = null!;
    private ToolStripStatusLabel sayiEtiketi = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _motor.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        ustPanel = new Panel();
        lblSunucu = new Label();
        txtSunucu = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblKullanici = new Label();
        txtKullanici = new TextBox();
        btnBaglan = new Button();
        btnKes = new Button();
        lblBaglantiDurumu = new Label();
        icerikPanel = new Panel();
        lstMesajlar = new ListBox();
        grpKullanicilar = new GroupBox();
        lstKullanicilar = new ListBox();
        altPanel = new Panel();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnGecmisiKaydet = new Button();
        durumSeridi = new StatusStrip();
        durumEtiketi = new ToolStripStatusLabel();
        sayiEtiketi = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        SuspendLayout();

        // ---------- Üst panel: bağlantı ayarları ----------
        ustPanel.Dock = DockStyle.Top;
        ustPanel.Height = 100;
        ustPanel.BackColor = Color.FromArgb(240, 242, 245);

        lblSunucu.Text = "Sunucu IP:";
        lblSunucu.Location = new Point(14, 16);
        lblSunucu.Size = new Size(70, 26);
        lblSunucu.TextAlign = ContentAlignment.MiddleLeft;

        txtSunucu.Location = new Point(88, 14);
        txtSunucu.Size = new Size(130, 25);
        txtSunucu.Text = "127.0.0.1";

        lblPort.Text = "Port:";
        lblPort.Location = new Point(230, 16);
        lblPort.Size = new Size(38, 26);
        lblPort.TextAlign = ContentAlignment.MiddleLeft;

        numPort.Location = new Point(270, 14);
        numPort.Size = new Size(84, 25);
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        lblKullanici.Text = "Kullanıcı adı:";
        lblKullanici.Location = new Point(366, 16);
        lblKullanici.Size = new Size(86, 26);
        lblKullanici.TextAlign = ContentAlignment.MiddleLeft;

        txtKullanici.Location = new Point(456, 14);
        txtKullanici.Size = new Size(140, 25);

        btnBaglan.Text = "Bağlan";
        btnBaglan.Location = new Point(14, 56);
        btnBaglan.Size = new Size(110, 30);
        btnBaglan.BackColor = Color.FromArgb(214, 240, 219);
        btnBaglan.FlatStyle = FlatStyle.System;

        btnKes.Text = "Bağlantıyı Kes";
        btnKes.Location = new Point(132, 56);
        btnKes.Size = new Size(124, 30);
        btnKes.BackColor = Color.FromArgb(250, 224, 224);
        btnKes.FlatStyle = FlatStyle.System;

        lblBaglantiDurumu.Text = "BAĞLI DEĞİL";
        lblBaglantiDurumu.Location = new Point(270, 56);
        lblBaglantiDurumu.Size = new Size(190, 30);
        lblBaglantiDurumu.TextAlign = ContentAlignment.MiddleCenter;
        lblBaglantiDurumu.BackColor = Color.Gainsboro;
        lblBaglantiDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        lblBaglantiDurumu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblBaglantiDurumu.BorderStyle = BorderStyle.FixedSingle;

        ustPanel.Controls.Add(lblSunucu);
        ustPanel.Controls.Add(txtSunucu);
        ustPanel.Controls.Add(lblPort);
        ustPanel.Controls.Add(numPort);
        ustPanel.Controls.Add(lblKullanici);
        ustPanel.Controls.Add(txtKullanici);
        ustPanel.Controls.Add(btnBaglan);
        ustPanel.Controls.Add(btnKes);
        ustPanel.Controls.Add(lblBaglantiDurumu);

        // ---------- Mesaj yazma alanı ----------
        altPanel.Dock = DockStyle.Bottom;
        altPanel.Height = 52;
        altPanel.Padding = new Padding(10, 8, 10, 8);

        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Multiline = true;
        txtMesaj.Font = new Font("Segoe UI", 10F);
        txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın  (özel mesaj: /ozel kullanici mesaj)";

        btnGonder.Text = "Gönder";
        btnGonder.Dock = DockStyle.Right;
        btnGonder.Width = 100;
        btnGonder.FlatStyle = FlatStyle.System;

        btnGecmisiKaydet.Text = "Geçmişi Kaydet";
        btnGecmisiKaydet.Dock = DockStyle.Right;
        btnGecmisiKaydet.Width = 126;
        btnGecmisiKaydet.FlatStyle = FlatStyle.System;

        altPanel.Controls.Add(txtMesaj);
        altPanel.Controls.Add(btnGonder);
        altPanel.Controls.Add(btnGecmisiKaydet);

        // ---------- Mesaj listesi ve kullanıcılar ----------
        lstMesajlar.Dock = DockStyle.Fill;
        lstMesajlar.Font = new Font("Consolas", 10F);
        lstMesajlar.IntegralHeight = false;
        lstMesajlar.HorizontalScrollbar = true;
        lstMesajlar.DrawMode = DrawMode.OwnerDrawFixed;
        lstMesajlar.ItemHeight = 20;

        lstKullanicilar.Dock = DockStyle.Fill;
        lstKullanicilar.Font = new Font("Segoe UI", 9.75F);
        lstKullanicilar.IntegralHeight = false;

        grpKullanicilar.Text = "Odadakiler";
        grpKullanicilar.Dock = DockStyle.Right;
        grpKullanicilar.Width = 190;
        grpKullanicilar.Padding = new Padding(8, 4, 8, 8);
        grpKullanicilar.Controls.Add(lstKullanicilar);

        icerikPanel.Dock = DockStyle.Fill;
        icerikPanel.Padding = new Padding(10, 8, 10, 0);
        icerikPanel.Controls.Add(lstMesajlar);
        icerikPanel.Controls.Add(grpKullanicilar);

        // ---------- Durum şeridi ----------
        durumEtiketi.Text = "Bağlanmak için sunucu bilgilerini girin.";
        durumEtiketi.Spring = true;
        durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;

        sayiEtiketi.Text = "Mesaj: 0";
        sayiEtiketi.BorderSides = ToolStripStatusLabelBorderSides.Left;

        durumSeridi.Items.AddRange(new ToolStripItem[] { durumEtiketi, sayiEtiketi });

        // ---------- Form ----------
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 560);
        MinimumSize = new Size(700, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Sohbet İstemcisi";
        Controls.Add(icerikPanel);
        Controls.Add(altPanel);
        Controls.Add(ustPanel);
        Controls.Add(durumSeridi);

        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

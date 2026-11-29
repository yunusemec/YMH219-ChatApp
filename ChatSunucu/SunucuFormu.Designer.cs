namespace ChatSunucu;

partial class SunucuFormu
{
    private System.ComponentModel.IContainer components = null!;

    private Panel ustPanel = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Button btnBaslat = null!;
    private Button btnDurdur = null!;
    private Label lblSunucuDurumu = null!;
    private Label lblDuyuru = null!;
    private TextBox txtDuyuru = null!;
    private Button btnDuyuruGonder = null!;

    private SplitContainer bolucu = null!;
    private GroupBox grpIstemciler = null!;
    private ListView lstIstemciler = null!;
    private ColumnHeader colKullanici = null!;
    private ColumnHeader colAdres = null!;
    private ColumnHeader colZaman = null!;
    private GroupBox grpGunluk = null!;
    private ListBox lstGunluk = null!;

    private StatusStrip durumSeridi = null!;
    private ToolStripStatusLabel durumEtiketi = null!;
    private ToolStripStatusLabel istemciEtiketi = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        ustPanel = new Panel();
        lblPort = new Label();
        numPort = new NumericUpDown();
        btnBaslat = new Button();
        btnDurdur = new Button();
        lblSunucuDurumu = new Label();
        lblDuyuru = new Label();
        txtDuyuru = new TextBox();
        btnDuyuruGonder = new Button();
        bolucu = new SplitContainer();
        grpIstemciler = new GroupBox();
        lstIstemciler = new ListView();
        colKullanici = new ColumnHeader();
        colAdres = new ColumnHeader();
        colZaman = new ColumnHeader();
        grpGunluk = new GroupBox();
        lstGunluk = new ListBox();
        durumSeridi = new StatusStrip();
        durumEtiketi = new ToolStripStatusLabel();
        istemciEtiketi = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bolucu).BeginInit();
        bolucu.Panel1.SuspendLayout();
        bolucu.Panel2.SuspendLayout();
        bolucu.SuspendLayout();
        SuspendLayout();

        // ---------- Üst panel ----------
        ustPanel.Dock = DockStyle.Top;
        ustPanel.Height = 104;
        ustPanel.BackColor = Color.FromArgb(240, 242, 245);

        lblPort.Text = "Port:";
        lblPort.Location = new Point(14, 18);
        lblPort.Size = new Size(40, 26);
        lblPort.TextAlign = ContentAlignment.MiddleLeft;

        numPort.Location = new Point(56, 16);
        numPort.Size = new Size(90, 25);
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        btnBaslat.Text = "Sunucuyu Başlat";
        btnBaslat.Location = new Point(158, 14);
        btnBaslat.Size = new Size(140, 30);
        btnBaslat.BackColor = Color.FromArgb(214, 240, 219);
        btnBaslat.FlatStyle = FlatStyle.System;

        btnDurdur.Text = "Sunucuyu Durdur";
        btnDurdur.Location = new Point(306, 14);
        btnDurdur.Size = new Size(140, 30);
        btnDurdur.BackColor = Color.FromArgb(250, 224, 224);
        btnDurdur.FlatStyle = FlatStyle.System;

        lblSunucuDurumu.Text = "DURDURULDU";
        lblSunucuDurumu.Location = new Point(464, 14);
        lblSunucuDurumu.Size = new Size(190, 30);
        lblSunucuDurumu.TextAlign = ContentAlignment.MiddleCenter;
        lblSunucuDurumu.BackColor = Color.Gainsboro;
        lblSunucuDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        lblSunucuDurumu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSunucuDurumu.BorderStyle = BorderStyle.FixedSingle;

        lblDuyuru.Text = "Duyuru:";
        lblDuyuru.Location = new Point(14, 62);
        lblDuyuru.Size = new Size(56, 26);
        lblDuyuru.TextAlign = ContentAlignment.MiddleLeft;

        txtDuyuru.Location = new Point(72, 62);
        txtDuyuru.Size = new Size(470, 25);
        txtDuyuru.PlaceholderText = "Odadaki herkese gönderilecek sistem mesajı";

        btnDuyuruGonder.Text = "Gönder";
        btnDuyuruGonder.Location = new Point(552, 60);
        btnDuyuruGonder.Size = new Size(102, 29);
        btnDuyuruGonder.FlatStyle = FlatStyle.System;

        ustPanel.Controls.Add(lblPort);
        ustPanel.Controls.Add(numPort);
        ustPanel.Controls.Add(btnBaslat);
        ustPanel.Controls.Add(btnDurdur);
        ustPanel.Controls.Add(lblSunucuDurumu);
        ustPanel.Controls.Add(lblDuyuru);
        ustPanel.Controls.Add(txtDuyuru);
        ustPanel.Controls.Add(btnDuyuruGonder);

        // ---------- Bağlı istemciler ----------
        colKullanici.Text = "Kullanıcı Adı";
        colKullanici.Width = 170;
        colAdres.Text = "IP:Port";
        colAdres.Width = 190;
        colZaman.Text = "Bağlanma Zamanı";
        colZaman.Width = 160;

        lstIstemciler.Dock = DockStyle.Fill;
        lstIstemciler.View = View.Details;
        lstIstemciler.FullRowSelect = true;
        lstIstemciler.GridLines = true;
        lstIstemciler.HideSelection = false;
        lstIstemciler.Columns.AddRange(new[] { colKullanici, colAdres, colZaman });

        grpIstemciler.Text = "Bağlı İstemciler";
        grpIstemciler.Dock = DockStyle.Fill;
        grpIstemciler.Padding = new Padding(8, 4, 8, 8);
        grpIstemciler.Controls.Add(lstIstemciler);

        // ---------- Günlük ----------
        lstGunluk.Dock = DockStyle.Fill;
        lstGunluk.Font = new Font("Consolas", 9.75F);
        lstGunluk.IntegralHeight = false;
        lstGunluk.HorizontalScrollbar = true;

        grpGunluk.Text = "Sunucu Günlüğü";
        grpGunluk.Dock = DockStyle.Fill;
        grpGunluk.Padding = new Padding(8, 4, 8, 8);
        grpGunluk.Controls.Add(lstGunluk);

        bolucu.Dock = DockStyle.Fill;
        bolucu.Orientation = Orientation.Horizontal;
        bolucu.SplitterDistance = 200;
        bolucu.Panel1.Controls.Add(grpIstemciler);
        bolucu.Panel2.Controls.Add(grpGunluk);

        // ---------- Durum şeridi ----------
        durumEtiketi.Text = "Sunucu durduruldu.";
        durumEtiketi.Spring = true;
        durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;

        istemciEtiketi.Text = "Bağlı istemci: 0";
        istemciEtiketi.BorderSides = ToolStripStatusLabelBorderSides.Left;

        durumSeridi.Items.AddRange(new ToolStripItem[] { durumEtiketi, istemciEtiketi });

        // ---------- Form ----------
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 600);
        MinimumSize = new Size(720, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Sohbet Sunucusu";
        Controls.Add(bolucu);
        Controls.Add(ustPanel);
        Controls.Add(durumSeridi);

        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        bolucu.Panel1.ResumeLayout(false);
        bolucu.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)bolucu).EndInit();
        bolucu.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}

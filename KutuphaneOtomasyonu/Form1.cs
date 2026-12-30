using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KutuphaneOtomasyonu.Business;
using KutuphaneOtomasyonu.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form1 : XtraForm
    {
        private PanelControl pnlMenu;
        private PanelControl pnlUst;
        private PanelControl pnlIcerik;
        private LabelControl lblSayfaBaslik;

        private readonly OduncService _oduncService = new OduncService();

        public Form1()
        {
            InitializeComponent();
            InitializeMainUI();
            DashboardGoster();
        }

        private void InitializeMainUI()
        {
            Text = "Kütüphane Otomasyonu";
            Size = new Size(1240, 720);
            MinimumSize = new Size(1200, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Clear();

            // Sol Menü Paneli
            pnlMenu = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 265,
                BorderStyle = BorderStyles.NoBorder
            };
            pnlMenu.Appearance.BackColor = Color.FromArgb(30, 39, 56);
            pnlMenu.Appearance.Options.UseBackColor = true;

            var lblLogo = new LabelControl
            {
                Text = "KÜTÜPHANE\nOTOMASYONU",
                Location = new Point(24, 24),
                AutoSizeMode = LabelAutoSizeMode.Default
            };
            lblLogo.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblLogo.Appearance.Options.UseFont = true;
            lblLogo.Appearance.ForeColor = Color.White;
            lblLogo.Appearance.Options.UseForeColor = true;
            pnlMenu.Controls.Add(lblLogo);

            int y = 110;
            pnlMenu.Controls.Add(MenuButonuOlustur("  🏠  Ana Sayfa", y, (s, e) => DashboardGoster()));
            y += 50;
            pnlMenu.Controls.Add(MenuButonuOlustur("  📚  Kitap Yönetimi", y, (s, e) => IcerikYukle(new KitapYonetimControl(), "Kitap Yönetimi")));
            y += 50;
            pnlMenu.Controls.Add(MenuButonuOlustur("  👥  Üye Yönetimi", y, (s, e) => IcerikYukle(new UyeYonetimControl(), "Üye Yönetimi")));
            y += 50;
            pnlMenu.Controls.Add(MenuButonuOlustur("  🔄  Ödünç / İade", y, (s, e) => IcerikYukle(new OduncControl(), "Ödünç / İade İşlemleri")));
            y += 50;
            pnlMenu.Controls.Add(MenuButonuOlustur("  🤖  Yapay Zeka Asistanı", y, (s, e) => IcerikYukle(new YapayZekaControl(), "Yapay Zeka Asistanı")));
            y += 50;
            pnlMenu.Controls.Add(MenuButonuOlustur("  ⚙️  Admin Ayarları", y, (s, e) =>
            {
                using (var frm = new AdminAyarlariForm())
                    frm.ShowDialog(this);
            }));

            // Çıkış butonu en altta sabit
            var btnCikis = MenuButonuOlustur("  🚪  Çıkış Yap", 0, (s, e) => Application.Exit(), Color.FromArgb(155, 44, 44));
            btnCikis.Dock = DockStyle.Bottom;
            btnCikis.Height = 48;
            pnlMenu.Controls.Add(btnCikis);

            // Üst Başlık Paneli
            pnlUst = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 60,
                BorderStyle = BorderStyles.Simple
            };
            lblSayfaBaslik = new LabelControl
            {
                Text = "Ana Sayfa",
                Location = new Point(24, 16)
            };
            lblSayfaBaslik.Appearance.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblSayfaBaslik.Appearance.Options.UseFont = true;
            pnlUst.Controls.Add(lblSayfaBaslik);

            // Orta İçerik Paneli
            pnlIcerik = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder
            };

            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(pnlMenu);
        }

        private SimpleButton MenuButonuOlustur(string metin, int y, EventHandler tiklama, Color? ozelRenk = null)
        {
            Color normalRenk = ozelRenk ?? Color.FromArgb(42, 54, 77);
            Color hoverRenk = ozelRenk.HasValue ? Color.FromArgb(185, 55, 55) : Color.FromArgb(58, 74, 105);

            var btn = new SimpleButton
            {
                Text = metin,
                Location = new Point(14, y),
                Size = new Size(237, 42),
                ButtonStyle = BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            btn.Appearance.BackColor = normalRenk;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.Appearance.Options.UseTextOptions = true;

            btn.AppearanceHovered.BackColor = hoverRenk;
            btn.AppearanceHovered.ForeColor = Color.White;
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.AppearanceHovered.Options.UseForeColor = true;

            btn.Click += tiklama;
            return btn;
        }

        public void IcerikYukle(Control kontrol, string baslik)
        {
            lblSayfaBaslik.Text = baslik;
            pnlIcerik.Controls.Clear();
            kontrol.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(kontrol);
        }

        private void DashboardGoster()
        {
            lblSayfaBaslik.Text = "Ana Sayfa - Genel İstatistikler";
            pnlIcerik.Controls.Clear();

            var ist = _oduncService.GetDashboardIstatistikleri();

            var container = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder
            };

            container.Controls.Add(KartOlustur("Toplam Kitap", ist.ToplamKitap.ToString(), Color.FromArgb(41, 128, 185), new Point(24, 30)));
            container.Controls.Add(KartOlustur("Toplam Üye", ist.ToplamUye.ToString(), Color.FromArgb(39, 174, 96), new Point(249, 30)));
            container.Controls.Add(KartOlustur("Aktif Ödünç", ist.AktifOdunc.ToString(), Color.FromArgb(243, 156, 18), new Point(474, 30)));
            container.Controls.Add(KartOlustur("Gecikmiş İade", ist.GecikmisOdunc.ToString(), Color.FromArgb(192, 57, 43), new Point(699, 30)));

            var btnYenile = new SimpleButton
            {
                Text = "İstatistikleri Yenile",
                Location = new Point(24, 195),
                Size = new Size(180, 38)
            };
            btnYenile.Click += (s, e) => DashboardGoster();
            container.Controls.Add(btnYenile);

            pnlIcerik.Controls.Add(container);
        }

        private PanelControl KartOlustur(string baslik, string deger, Color renk, Point konum)
        {
            var kart = new PanelControl
            {
                Location = konum,
                Size = new Size(205, 135),
                BorderStyle = BorderStyles.NoBorder
            };
            kart.Appearance.BackColor = renk;
            kart.Appearance.Options.UseBackColor = true;

            var lblBaslik = new LabelControl
            {
                Text = baslik,
                Location = new Point(18, 18)
            };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.ForeColor = Color.White;
            lblBaslik.Appearance.Options.UseForeColor = true;

            var lblDeger = new LabelControl
            {
                Text = deger,
                Location = new Point(18, 55)
            };
            lblDeger.Appearance.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblDeger.Appearance.Options.UseFont = true;
            lblDeger.Appearance.ForeColor = Color.White;
            lblDeger.Appearance.Options.UseForeColor = true;

            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(lblDeger);
            return kart;
        }

        private void YakindaMesaji(string modul)
        {
            XtraMessageBox.Show($"{modul} ekranı bir sonraki adımda eklenecek.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
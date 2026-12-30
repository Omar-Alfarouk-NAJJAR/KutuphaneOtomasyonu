using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneOtomasyonu.Business;
using KutuphaneOtomasyonu.DataAccess;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.Forms
{
    public class OduncControl : XtraUserControl
    {
        private readonly OduncService _oduncService = new OduncService();
        private readonly OduncRepository _oduncRepo = new OduncRepository();
        private readonly KitapRepository _kitapRepo = new KitapRepository();
        private readonly UyeRepository _uyeRepo = new UyeRepository();

        private GridControl gridOduncler;
        private GridView gridView;

        private LookUpEdit lkpUye, lkpKitap;
        private DateEdit dtpOduncTarihi;
        private SpinEdit spnGun, spnGunlukCeza;
        private CheckEdit chkSadeceAktif;

        private int _seciliIslemId = 0;

        public OduncControl()
        {
            InitializeUI();
            ListeleriYukle();
            IslemleriYukle();
        }

        private void InitializeUI()
        {
            Padding = new Padding(15);

            var pnlForm = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 320,
                Padding = new Padding(12)
            };

            int y = 12;
            pnlForm.Controls.Add(YeniLabel("Üye Seçiniz *:", y));
            lkpUye = new LookUpEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(290, 26)
            };
            lkpUye.Properties.NullText = "Aktif üye seçiniz...";
            lkpUye.Properties.DisplayMember = "AdSoyad";
            lkpUye.Properties.ValueMember = "Id";
            pnlForm.Controls.Add(lkpUye);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Kitap Seçiniz *:", y));
            lkpKitap = new LookUpEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(290, 26)
            };
            lkpKitap.Properties.NullText = "Mevcut kitap seçiniz...";
            lkpKitap.Properties.DisplayMember = "Baslik";
            lkpKitap.Properties.ValueMember = "Id";
            pnlForm.Controls.Add(lkpKitap);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Ödünç Tarihi:", y));
            dtpOduncTarihi = new DateEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(290, 26),
                DateTime = DateTime.Now
            };
            dtpOduncTarihi.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dtpOduncTarihi.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dtpOduncTarihi.Properties.Mask.EditMask = "dd.MM.yyyy";
            pnlForm.Controls.Add(dtpOduncTarihi);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Ödünç Süresi (Gün):", y));
            spnGun = new SpinEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(290, 26)
            };
            spnGun.Properties.MinValue = 1;
            spnGun.Properties.MaxValue = 60;
            spnGun.Properties.IsFloatValue = false;
            spnGun.Value = 14;
            pnlForm.Controls.Add(spnGun);

            y += 64;
            var btnOduncVer = new SimpleButton
            {
                Text = "Ödünç Ver",
                Location = new Point(14, y),
                Size = new Size(290, 38)
            };
            btnOduncVer.Click += BtnOduncVer_Click;
            pnlForm.Controls.Add(btnOduncVer);

            y += 48;
            var btnIadeAl = new SimpleButton
            {
                Text = "Seçili Kitabı İade Al",
                Location = new Point(14, y),
                Size = new Size(290, 38)
            };
            btnIadeAl.Click += BtnIadeAl_Click;
            pnlForm.Controls.Add(btnIadeAl);

            y += 52;
            chkSadeceAktif = new CheckEdit
            {
                Text = "Sadece Aktif Ödünçleri Göster",
                Location = new Point(14, y),
                Size = new Size(290, 24),
                Checked = false
            };
            chkSadeceAktif.CheckedChanged += (s, e) => IslemleriYukle();
            pnlForm.Controls.Add(chkSadeceAktif);

            y += 38;
            var btnTemizle = new SimpleButton
            {
                Text = "Formu Temizle",
                Location = new Point(14, y),
                Size = new Size(140, 34)
            };
            btnTemizle.Click += (s, e) => FormuTemizle();

            var btnPdf = new SimpleButton
            {
                Text = "PDF'e Aktar",
                Location = new Point(164, y),
                Size = new Size(140, 34)
            };
            btnPdf.Click += BtnPdf_Click;

            pnlForm.Controls.AddRange(new Control[] { btnTemizle, btnPdf });

            // Günlük Ceza Ayarı (Admin)
            y += 54;
            pnlForm.Controls.Add(YeniLabel("Günlük Gecikme Cezası (TL):", y));
            spnGunlukCeza = new SpinEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(185, 26)
            };
            spnGunlukCeza.Properties.MinValue = 0;
            spnGunlukCeza.Properties.MaxValue = 1000;
            spnGunlukCeza.Value = _oduncService.GetGunlukCeza();
            pnlForm.Controls.Add(spnGunlukCeza);

            var btnCezaKaydet = new SimpleButton
            {
                Text = "Kaydet",
                Location = new Point(206, y + 20),
                Size = new Size(98, 26)
            };
            btnCezaKaydet.Click += BtnCezaKaydet_Click;
            pnlForm.Controls.Add(btnCezaKaydet);

            // Sağ Tablo Paneli
            gridOduncler = new GridControl { Dock = DockStyle.Fill };
            gridView = new GridView(gridOduncler);
            gridOduncler.MainView = gridView;

            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ShowIndicator = true;
            gridView.OptionsView.ColumnAutoWidth = true;
            gridView.OptionsCustomization.AllowColumnResizing = false;
            gridView.OptionsCustomization.AllowColumnMoving = false;
            gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView.OptionsSelection.EnableAppearanceHideSelection = false;
            gridView.FocusRectStyle = DrawFocusRectStyle.None;
            gridView.OptionsFind.AlwaysVisible = true;
            gridView.CustomDrawRowIndicator += GridView_CustomDrawRowIndicator;
            gridView.CustomUnboundColumnData += GridView_CustomUnboundColumnData;
            gridView.RowClick += (s, e) => GridView_RowClick(e);

            var pnlGrid = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 0, 0),
                BorderStyle = BorderStyles.NoBorder
            };
            pnlGrid.Controls.Add(gridOduncler);

            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
        }

        private void GridView_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (!e.Info.IsRowIndicator) return;

            if (_seciliIslemId == 0 || e.RowHandle != gridView.FocusedRowHandle)
            {
                e.Info.ImageIndex = -1;
            }
        }

        private void GridView_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "GecikmeGunu" && e.IsGetData)
            {
                var islem = e.Row as OduncIslem;
                if (islem != null)
                    e.Value = islem.GecikmeGunuHesapla();
            }
        }

        private LabelControl YeniLabel(string text, int y) => new LabelControl { Text = text, Location = new Point(14, y) };

        private void ListeleriYukle()
        {
            lkpUye.Properties.DataSource = _uyeRepo.GetAll().Where(u => u.Aktif).ToList();
            lkpUye.Properties.Columns.Clear();
            lkpUye.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Üye"));
            lkpUye.Properties.ShowHeader = false;
            lkpUye.Properties.ShowFooter = false;

            lkpKitap.Properties.DataSource = _kitapRepo.GetAll().Where(k => k.MevcutAdet > 0).ToList();
            lkpKitap.Properties.Columns.Clear();
            lkpKitap.Properties.Columns.Add(new LookUpColumnInfo("Baslik", "Kitap"));
            lkpKitap.Properties.ShowHeader = false;
            lkpKitap.Properties.ShowFooter = false;
        }

        private void IslemleriYukle()
        {
            decimal gunlukCeza = _oduncService.GetGunlukCeza();
            var liste = _oduncRepo.GetAll();
            if (chkSadeceAktif.Checked)
                liste = liste.Where(x => x.IadeTarihi == null).ToList();

            foreach (var item in liste)
            {
                if (item.Durum == "Ödünçte")
                {
                    int gecikme = item.GecikmeGunuHesapla();
                    item.CezaTutari = gecikme > 0 ? gecikme * gunlukCeza : 0;
                }
            }

            gridOduncler.DataSource = liste;
            gridView.PopulateColumns();
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;

            if (gridView.Columns["GecikmeGunu"] == null)
            {
                var colGecikme = gridView.Columns.AddVisible("GecikmeGunu", "Gecikme (Gün)");
                colGecikme.UnboundType = UnboundColumnType.Integer;
            }

            string[] gizliSutunlar = { "KitapId", "UyeId", "OlusturmaTarihi" };
            foreach (var col in gizliSutunlar)
            {
                if (gridView.Columns[col] != null)
                    gridView.Columns[col].Visible = false;
            }

            SutunAyarla("Id", "İşlem ID", 0, 55);
            SutunAyarla("UyeAdSoyad", "Üye", 1, 130);
            SutunAyarla("KitapBaslik", "Kitap", 2, 145);
            SutunAyarla("OduncTarihi", "Ödünç Tarihi", 3, 95);
            SutunAyarla("SonTeslimTarihi", "Son Teslim", 4, 95);
            SutunAyarla("IadeTarihi", "İade Tarihi", 5, 95);
            SutunAyarla("Durum", "Durum", 6, 80);
            SutunAyarla("GecikmeGunu", "Gecikme (Gün)", 7, 85);
            SutunAyarla("CezaTutari", "Ceza (TL)", 8, 75);

            gridOduncler.Invalidate();
        }

        private void SutunAyarla(string alanAdi, string baslik, int sira, int genislik)
        {
            var col = gridView.Columns[alanAdi];
            if (col == null) return;
            col.Caption = baslik;
            col.VisibleIndex = sira;
            col.Width = genislik;
            col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
        }

        private void GridView_RowClick(RowClickEventArgs e)
        {
            if (e.RowHandle < 0) return;

            var islem = gridView.GetRow(e.RowHandle) as OduncIslem;
            if (islem == null) return;

            _seciliIslemId = islem.Id;
            gridView.FocusedRowHandle = e.RowHandle;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = true;
            gridOduncler.Invalidate();

            lkpUye.EditValue = islem.UyeId;
            lkpKitap.EditValue = islem.KitapId;
            dtpOduncTarihi.DateTime = islem.OduncTarihi;

            int gunFarki = (islem.SonTeslimTarihi.Date - islem.OduncTarihi.Date).Days;
            spnGun.Value = Math.Max(1, Math.Min(60, gunFarki));
        }

        private void BtnCezaKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                _oduncService.SetGunlukCeza(spnGunlukCeza.Value);
                IslemleriYukle();
                XtraMessageBox.Show($"Günlük gecikme cezası {spnGunlukCeza.Value:0.##} TL olarak güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOduncVer_Click(object sender, EventArgs e)
        {
            try
            {
                if (lkpUye.EditValue == null || lkpKitap.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen üye ve kitap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int uyeId = Convert.ToInt32(lkpUye.EditValue);
                int kitapId = Convert.ToInt32(lkpKitap.EditValue);
                int gun = Convert.ToInt32(spnGun.Value);
                DateTime oduncTarihi = dtpOduncTarihi.DateTime;

                _oduncService.KitapOduncVer(kitapId, uyeId, gun, oduncTarihi);
                ListeleriYukle();
                IslemleriYukle();
                FormuTemizle();
                XtraMessageBox.Show("Kitap başarıyla ödünç verildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIadeAl_Click(object sender, EventArgs e)
        {
            try
            {
                if (_seciliIslemId == 0)
                {
                    XtraMessageBox.Show("Lütfen iade alınacak işlemi tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal ceza = _oduncService.KitapIadeAl(_seciliIslemId);
                ListeleriYukle();
                IslemleriYukle();
                FormuTemizle();

                string mesaj = ceza > 0
                    ? $"Kitap iade alındı.\nGecikme cezası: {ceza:0.00} TL"
                    : "Kitap zamanında iade alındı. Ceza yok.";

                XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PDF Dosyası|*.pdf", FileName = "OduncListesi.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridOduncler.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show("Ödünç listesi PDF olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliIslemId = 0;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridOduncler.Invalidate();
            lkpUye.EditValue = null;
            lkpKitap.EditValue = null;
            dtpOduncTarihi.DateTime = DateTime.Now;
            spnGun.Value = 14;
        }
    }
}
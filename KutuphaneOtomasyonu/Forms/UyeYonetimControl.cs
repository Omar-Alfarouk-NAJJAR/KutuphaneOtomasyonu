using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneOtomasyonu.Business;
using KutuphaneOtomasyonu.DataAccess;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.Forms
{
    public class UyeYonetimControl : XtraUserControl
    {
        private readonly UyeRepository _uyeRepo = new UyeRepository();
        private readonly OduncRepository _oduncRepo = new OduncRepository();
        private readonly OduncService _oduncService = new OduncService();

        private GridControl gridUyeler;
        private GridView gridView;

        private TextEdit txtAdSoyad, txtEmail, txtTelefon;
        private CheckEdit chkAktif;
        private SpinEdit spnCeza;

        private int _seciliUyeId = 0;

        public UyeYonetimControl()
        {
            InitializeUI();
            UyeleriYukle();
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
            pnlForm.Controls.Add(YeniLabel("Ad Soyad *:", y));
            txtAdSoyad = YeniText(y + 20);
            pnlForm.Controls.Add(txtAdSoyad);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("E-posta:", y));
            txtEmail = YeniText(y + 20);
            pnlForm.Controls.Add(txtEmail);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Telefon:", y));
            txtTelefon = YeniText(y + 20);
            pnlForm.Controls.Add(txtTelefon);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Toplam Ceza (TL):", y));
            spnCeza = new SpinEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(290, 26)
            };
            spnCeza.Properties.MinValue = 0;
            spnCeza.Properties.MaxValue = 100000;
            spnCeza.Value = 0;
            pnlForm.Controls.Add(spnCeza);

            y += 58;
            chkAktif = new CheckEdit
            {
                Text = "Aktif Üye",
                Location = new Point(14, y + 6),
                Checked = true
            };
            pnlForm.Controls.Add(chkAktif);

            y += 48;
            var btnEkle = new SimpleButton { Text = "Ekle", Location = new Point(14, y), Size = new Size(92, 34) };
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = new SimpleButton { Text = "Güncelle", Location = new Point(113, y), Size = new Size(92, 34) };
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = new SimpleButton { Text = "Sil", Location = new Point(212, y), Size = new Size(92, 34) };
            btnSil.Click += BtnSil_Click;

            y += 42;
            var btnTemizle = new SimpleButton { Text = "Formu Temizle", Location = new Point(14, y), Size = new Size(140, 34) };
            btnTemizle.Click += (s, e) => FormuTemizle();

            var btnPdf = new SimpleButton { Text = "PDF'e Aktar", Location = new Point(164, y), Size = new Size(140, 34) };
            btnPdf.Click += BtnPdf_Click;

            pnlForm.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle, btnPdf });

            // Sağ Tablo Paneli
            gridUyeler = new GridControl { Dock = DockStyle.Fill };
            gridView = new GridView(gridUyeler);
            gridUyeler.MainView = gridView;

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
            gridView.RowClick += (s, e) => GridView_RowClick(e);

            var pnlGrid = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 0, 0),
                BorderStyle = BorderStyles.NoBorder
            };
            pnlGrid.Controls.Add(gridUyeler);

            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
        }

        private void GridView_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (!e.Info.IsRowIndicator) return;

            if (_seciliUyeId == 0 || e.RowHandle != gridView.FocusedRowHandle)
            {
                e.Info.ImageIndex = -1;
            }
        }

        private LabelControl YeniLabel(string text, int y) => new LabelControl { Text = text, Location = new Point(14, y) };
        private TextEdit YeniText(int y) => new TextEdit { Location = new Point(14, y), Size = new Size(290, 26) };

        private void UyeleriYukle()
        {
            var uyeler = _uyeRepo.GetAll();
            var aktifOduncler = _oduncRepo.GetAll().Where(o => o.Durum == "Ödünçte").ToList();
            decimal gunlukCeza = _oduncService.GetGunlukCeza();

            foreach (var uye in uyeler)
            {
                decimal canliCeza = aktifOduncler
                    .Where(o => o.UyeId == uye.Id)
                    .Sum(o => o.GecikmeGunuHesapla() * gunlukCeza);

                uye.ToplamCeza += canliCeza;
            }

            gridUyeler.DataSource = uyeler;
            gridView.PopulateColumns();
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;

            if (gridView.Columns["OlusturmaTarihi"] != null)
                gridView.Columns["OlusturmaTarihi"].Visible = false;

            SutunAyarla("Id", "Üye ID", 0, 60);
            SutunAyarla("AdSoyad", "Ad Soyad", 1, 160);
            SutunAyarla("Email", "E-posta", 2, 160);
            SutunAyarla("Telefon", "Telefon", 3, 110);
            SutunAyarla("KayitTarihi", "Kayıt Tarihi", 4, 100);
            SutunAyarla("Aktif", "Aktif", 5, 60);
            SutunAyarla("ToplamCeza", "Ceza (TL)", 6, 80);

            gridUyeler.Invalidate();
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

            var uye = gridView.GetRow(e.RowHandle) as Uye;
            if (uye == null) return;

            _seciliUyeId = uye.Id;
            gridView.FocusedRowHandle = e.RowHandle;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = true;
            gridUyeler.Invalidate();

            txtAdSoyad.Text = uye.AdSoyad;
            txtEmail.Text = uye.Email;
            txtTelefon.Text = uye.Telefon;
            chkAktif.Checked = uye.Aktif;
            spnCeza.Value = uye.ToplamCeza;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
                {
                    XtraMessageBox.Show("Lütfen üyenin adını ve soyadını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var uye = new Uye
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    KayitTarihi = DateTime.Now,
                    Aktif = chkAktif.Checked,
                    ToplamCeza = spnCeza.Value
                };

                _uyeRepo.Add(uye);
                UyeleriYukle();
                FormuTemizle();
                XtraMessageBox.Show("Üye başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (_seciliUyeId == 0)
                {
                    XtraMessageBox.Show("Lütfen güncellenecek üyeyi tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var mevcut = _uyeRepo.GetById(_seciliUyeId);
                if (mevcut == null) return;

                mevcut.AdSoyad = txtAdSoyad.Text.Trim();
                mevcut.Email = txtEmail.Text.Trim();
                mevcut.Telefon = txtTelefon.Text.Trim();
                mevcut.Aktif = chkAktif.Checked;
                mevcut.ToplamCeza = spnCeza.Value;

                _uyeRepo.Update(mevcut);
                UyeleriYukle();
                FormuTemizle();
                XtraMessageBox.Show("Üye güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (_seciliUyeId == 0)
                {
                    XtraMessageBox.Show("Lütfen silinecek üyeyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (XtraMessageBox.Show("Seçili üyeyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _uyeRepo.Delete(_seciliUyeId);
                    UyeleriYukle();
                    FormuTemizle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası (Üyenin ödünç kaydı olabilir):\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PDF Dosyası|*.pdf", FileName = "UyeListesi.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridUyeler.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show("Üye listesi PDF olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliUyeId = 0;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridUyeler.Invalidate();
            txtAdSoyad.Text = "";
            txtEmail.Text = "";
            txtTelefon.Text = "";
            chkAktif.Checked = true;
            spnCeza.Value = 0;
        }
    }
}
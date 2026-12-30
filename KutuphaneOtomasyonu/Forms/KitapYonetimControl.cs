using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneOtomasyonu.DataAccess;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.Forms
{
    public class KitapYonetimControl : XtraUserControl
    {
        private readonly KitapRepository _kitapRepo = new KitapRepository();
        private readonly KategoriRepository _kategoriRepo = new KategoriRepository();

        private GridControl gridKitaplar;
        private GridView gridView;
        private RepositoryItemMemoEdit _memoOzetEdit;

        private TextEdit txtISBN, txtBaslik, txtYazar, txtRafNo;
        private SpinEdit spnStok, spnYayinYili;
        private LookUpEdit lkpKategori;
        private MemoEdit txtOzet;

        private int _seciliKitapId = 0;

        public KitapYonetimControl()
        {
            InitializeUI();
            KategorileriYukle();
            KitaplariYukle();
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
            pnlForm.Controls.Add(YeniLabel("ISBN:", y));
            txtISBN = YeniText(y + 20);
            pnlForm.Controls.Add(txtISBN);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Kitap Başlığı *:", y));
            txtBaslik = YeniText(y + 20);
            pnlForm.Controls.Add(txtBaslik);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Yazar *:", y));
            txtYazar = YeniText(y + 20);
            pnlForm.Controls.Add(txtYazar);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Kategori *:", y));
            lkpKategori = new LookUpEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(254, 26)
            };
            lkpKategori.Properties.NullText = "Kategori seçiniz...";
            lkpKategori.Properties.DisplayMember = "Ad";
            lkpKategori.Properties.ValueMember = "Id";
            pnlForm.Controls.Add(lkpKategori);

            var btnKategoriEkle = new SimpleButton
            {
                Text = "+",
                Location = new Point(272, y + 20),
                Size = new Size(32, 26),
                ToolTip = "Yeni Kategori Ekle"
            };
            btnKategoriEkle.Click += (s, e) =>
            {
                string yeniAd = XtraInputBox.Show("Yeni kategori adını giriniz:", "Kategori Ekle", "");
                if (!string.IsNullOrWhiteSpace(yeniAd))
                {
                    _kategoriRepo.Add(new Kategori { Ad = yeniAd.Trim() });
                    KategorileriYukle();
                }
            };
            pnlForm.Controls.Add(btnKategoriEkle);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Stok Adedi:", y));
            spnStok = new SpinEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(135, 26)
            };
            spnStok.Properties.MinValue = 1;
            spnStok.Properties.MaxValue = 1000;
            spnStok.Properties.IsFloatValue = false;
            spnStok.Value = 1;
            pnlForm.Controls.Add(spnStok);

            var lblYil = YeniLabel("Yayın Yılı:", y);
            lblYil.Location = new Point(165, y);
            pnlForm.Controls.Add(lblYil);
            spnYayinYili = new SpinEdit
            {
                Location = new Point(165, y + 20),
                Size = new Size(139, 26)
            };
            spnYayinYili.Properties.MinValue = 1000;
            spnYayinYili.Properties.MaxValue = DateTime.Now.Year + 1;
            spnYayinYili.Properties.IsFloatValue = false;
            spnYayinYili.Value = DateTime.Now.Year;
            pnlForm.Controls.Add(spnYayinYili);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Raf No:", y));
            txtRafNo = YeniText(y + 20);
            pnlForm.Controls.Add(txtRafNo);

            y += 58;
            pnlForm.Controls.Add(YeniLabel("Özet:", y));
            txtOzet = new MemoEdit
            {
                Location = new Point(14, y + 20),
                Size = new Size(290, 75)
            };
            pnlForm.Controls.Add(txtOzet);

            y += 108;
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
            gridKitaplar = new GridControl { Dock = DockStyle.Fill };
            gridView = new GridView(gridKitaplar);
            gridKitaplar.MainView = gridView;

            _memoOzetEdit = new RepositoryItemMemoEdit();
            gridKitaplar.RepositoryItems.Add(_memoOzetEdit);

            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ShowIndicator = true;
            gridView.OptionsView.ColumnAutoWidth = true;
            gridView.OptionsView.RowAutoHeight = true;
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
            pnlGrid.Controls.Add(gridKitaplar);

            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
        }

        private void GridView_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (!e.Info.IsRowIndicator) return;

            if (_seciliKitapId == 0 || e.RowHandle != gridView.FocusedRowHandle)
            {
                e.Info.ImageIndex = -1;
            }
        }

        private LabelControl YeniLabel(string text, int y) => new LabelControl { Text = text, Location = new Point(14, y) };
        private TextEdit YeniText(int y) => new TextEdit { Location = new Point(14, y), Size = new Size(290, 26) };

        private void KategorileriYukle()
        {
            lkpKategori.Properties.DataSource = _kategoriRepo.GetAll();
            lkpKategori.Properties.Columns.Clear();
            lkpKategori.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kategori"));
            lkpKategori.Properties.ShowHeader = false;
            lkpKategori.Properties.ShowFooter = false;
        }

        private void KitaplariYukle()
        {
            gridKitaplar.DataSource = _kitapRepo.GetAll();
            gridView.PopulateColumns();
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;

            if (gridView.Columns["KategoriId"] != null) gridView.Columns["KategoriId"].Visible = false;
            if (gridView.Columns["OlusturmaTarihi"] != null) gridView.Columns["OlusturmaTarihi"].Visible = false;

            SutunAyarla("Id", "Kitap ID", 0, 60);
            SutunAyarla("ISBN", "ISBN", 1, 95);
            SutunAyarla("Baslik", "Başlık", 2, 120);
            SutunAyarla("Yazar", "Yazar", 3, 110);
            SutunAyarla("KategoriAdi", "Kategori", 4, 85);
            SutunAyarla("StokAdedi", "Stok", 5, 50);
            SutunAyarla("MevcutAdet", "Mevcut", 6, 55);
            SutunAyarla("YayinYili", "Yayın Yılı", 7, 65);
            SutunAyarla("RafNo", "Raf No", 8, 55);
            SutunAyarla("Ozet", "Özet", 9, 220);

            if (gridView.Columns["Ozet"] != null)
                gridView.Columns["Ozet"].ColumnEdit = _memoOzetEdit;

            gridKitaplar.Invalidate();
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

            var kitap = gridView.GetRow(e.RowHandle) as Kitap;
            if (kitap == null) return;

            _seciliKitapId = kitap.Id;
            gridView.FocusedRowHandle = e.RowHandle;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = true;
            gridKitaplar.Invalidate();

            txtISBN.Text = kitap.ISBN;
            txtBaslik.Text = kitap.Baslik;
            txtYazar.Text = kitap.Yazar;
            lkpKategori.EditValue = kitap.KategoriId;
            spnStok.Value = kitap.StokAdedi;
            spnYayinYili.Value = kitap.YayinYili >= 1000 ? kitap.YayinYili : DateTime.Now.Year;
            txtRafNo.Text = kitap.RafNo;
            txtOzet.Text = kitap.Ozet;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (lkpKategori.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen bir kategori seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int stok = Convert.ToInt32(spnStok.Value);
                var kitap = new Kitap
                {
                    ISBN = txtISBN.Text.Trim(),
                    Baslik = txtBaslik.Text,
                    Yazar = txtYazar.Text,
                    KategoriId = Convert.ToInt32(lkpKategori.EditValue),
                    StokAdedi = stok,
                    MevcutAdet = stok,
                    YayinYili = Convert.ToInt32(spnYayinYili.Value),
                    RafNo = txtRafNo.Text.Trim(),
                    Ozet = txtOzet.Text.Trim()
                };

                _kitapRepo.Add(kitap);
                KitaplariYukle();
                FormuTemizle();
                XtraMessageBox.Show("Kitap başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (_seciliKitapId == 0)
                {
                    XtraMessageBox.Show("Lütfen güncellenecek kitabı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var mevcut = _kitapRepo.GetById(_seciliKitapId);
                if (mevcut == null) return;

                int yeniStok = Convert.ToInt32(spnStok.Value);
                int fark = yeniStok - mevcut.StokAdedi;

                mevcut.ISBN = txtISBN.Text.Trim();
                mevcut.Baslik = txtBaslik.Text;
                mevcut.Yazar = txtYazar.Text;
                mevcut.KategoriId = Convert.ToInt32(lkpKategori.EditValue);
                mevcut.StokAdedi = yeniStok;
                mevcut.MevcutAdet = Math.Max(0, mevcut.MevcutAdet + fark);
                mevcut.YayinYili = Convert.ToInt32(spnYayinYili.Value);
                mevcut.RafNo = txtRafNo.Text.Trim();
                mevcut.Ozet = txtOzet.Text.Trim();

                _kitapRepo.Update(mevcut);
                KitaplariYukle();
                FormuTemizle();
                XtraMessageBox.Show("Kitap güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (_seciliKitapId == 0)
                {
                    XtraMessageBox.Show("Lütfen silinecek kitabı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (XtraMessageBox.Show("Seçili kitabı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _kitapRepo.Delete(_seciliKitapId);
                    KitaplariYukle();
                    FormuTemizle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası (Kitap ödünç kaydında kullanılıyor olabilir):\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PDF Dosyası|*.pdf", FileName = "KitapListesi.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridKitaplar.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show("Kitap listesi PDF olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliKitapId = 0;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridKitaplar.Invalidate();
            txtISBN.Text = "";
            txtBaslik.Text = "";
            txtYazar.Text = "";
            lkpKategori.EditValue = null;
            spnStok.Value = 1;
            spnYayinYili.Value = DateTime.Now.Year;
            txtRafNo.Text = "";
            txtOzet.Text = "";
        }
    }
}
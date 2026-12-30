using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KutuphaneOtomasyonu.DataAccess;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.Forms
{
    public class AdminAyarlariForm : XtraForm
    {
        private readonly KullaniciRepository _repo = new KullaniciRepository();
        private readonly Kullanici _kullanici;

        private TextEdit txtKullaniciAdi;
        private TextEdit txtMevcutSifre;
        private TextEdit txtYeniSifre;
        private TextEdit txtYeniSifreTekrar;

        public AdminAyarlariForm(Kullanici aktifKullanici = null)
        {
            _kullanici = aktifKullanici ?? _repo.GetAll().FirstOrDefault();
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "Admin Hesap Ayarları";
            ClientSize = new Size(420, 355);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            int y = 20;
            var lblKadi = new LabelControl { Text = "Kullanıcı Adı *:", Location = new Point(30, y) };
            y += 22;
            txtKullaniciAdi = new TextEdit
            {
                Location = new Point(30, y),
                Size = new Size(360, 28),
                Text = _kullanici?.KullaniciAdi ?? ""
            };

            y += 42;
            var lblMevcut = new LabelControl { Text = "Mevcut Şifre *:", Location = new Point(30, y) };
            y += 22;
            txtMevcutSifre = new TextEdit { Location = new Point(30, y), Size = new Size(360, 28) };
            txtMevcutSifre.Properties.PasswordChar = '●';

            y += 42;
            var lblYeni = new LabelControl { Text = "Yeni Şifre (değiştirmek istemiyorsanız boş bırakın):", Location = new Point(30, y) };
            y += 22;
            txtYeniSifre = new TextEdit { Location = new Point(30, y), Size = new Size(360, 28) };
            txtYeniSifre.Properties.PasswordChar = '●';

            y += 42;
            var lblTekrar = new LabelControl { Text = "Yeni Şifre (Tekrar):", Location = new Point(30, y) };
            y += 22;
            txtYeniSifreTekrar = new TextEdit { Location = new Point(30, y), Size = new Size(360, 28) };
            txtYeniSifreTekrar.Properties.PasswordChar = '●';

            y += 48;
            var btnKaydet = new SimpleButton { Text = "Kaydet", Location = new Point(30, y), Size = new Size(172, 36) };
            btnKaydet.Click += BtnKaydet_Click;

            var btnIptal = new SimpleButton { Text = "İptal", Location = new Point(218, y), Size = new Size(172, 36) };
            btnIptal.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblKadi, txtKullaniciAdi,
                lblMevcut, txtMevcutSifre,
                lblYeni, txtYeniSifre,
                lblTekrar, txtYeniSifreTekrar,
                btnKaydet, btnIptal
            });

            AcceptButton = btnKaydet;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (_kullanici == null)
                    throw new Exception("Güncellenecek kullanıcı bulunamadı.");

                if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
                {
                    XtraMessageBox.Show("Kullanıcı adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMevcutSifre.Text))
                {
                    XtraMessageBox.Show("Değişiklik için mevcut şifrenizi girmelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
                {
                    XtraMessageBox.Show("Yeni şifreler birbiriyle eşleşmiyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _repo.GirisBilgileriniGuncelle(_kullanici.Id, txtKullaniciAdi.Text, txtMevcutSifre.Text, txtYeniSifre.Text);
                _kullanici.KullaniciAdi = txtKullaniciAdi.Text.Trim();

                XtraMessageBox.Show("Giriş bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
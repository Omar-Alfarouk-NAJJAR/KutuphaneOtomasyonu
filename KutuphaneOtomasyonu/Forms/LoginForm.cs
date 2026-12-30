using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KutuphaneOtomasyonu.DataAccess;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.Forms
{
    public class LoginForm : XtraForm
    {
        private TextEdit txtKullaniciAdi;
        private TextEdit txtSifre;
        private SimpleButton btnGiris;
        private SimpleButton btnCikis;

        public Kullanici GirisYapanKullanici { get; private set; }

        public LoginForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "Kütüphane Otomasyonu - Giriş";
            ClientSize = new Size(440, 315);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblBaslik = new LabelControl
            {
                Text = "Kütüphane Otomasyonu",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(20, 22),
                Size = new Size(400, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblBaslik.Appearance.Options.UseTextOptions = true;

            var lblAlt = new LabelControl
            {
                Text = "Personel Giriş Paneli (Varsayılan: admin / 1234)",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(20, 62),
                Size = new Size(400, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lblAlt.Appearance.ForeColor = Color.Gray;
            lblAlt.Appearance.Options.UseForeColor = true;
            lblAlt.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblAlt.Appearance.Options.UseTextOptions = true;

            var lblKadi = new LabelControl
            {
                Text = "Kullanıcı Adı:",
                Location = new Point(40, 106)
            };

            txtKullaniciAdi = new TextEdit
            {
                Location = new Point(40, 128),
                Size = new Size(360, 28),
                Text = "admin"
            };

            var lblSifre = new LabelControl
            {
                Text = "Şifre:",
                Location = new Point(40, 168)
            };

            txtSifre = new TextEdit
            {
                Location = new Point(40, 190),
                Size = new Size(360, 28)
            };
            txtSifre.Properties.PasswordChar = '●';

            btnGiris = new SimpleButton
            {
                Text = "Giriş Yap",
                Location = new Point(40, 240),
                Size = new Size(172, 38)
            };
            btnGiris.Click += BtnGiris_Click;

            btnCikis = new SimpleButton
            {
                Text = "Çıkış",
                Location = new Point(228, 240),
                Size = new Size(172, 38)
            };
            btnCikis.Click += (s, e) => Application.Exit();

            Controls.AddRange(new Control[]
            {
                lblBaslik, lblAlt, lblKadi, txtKullaniciAdi, lblSifre, txtSifre, btnGiris, btnCikis
            });

            AcceptButton = btnGiris;
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
                {
                    XtraMessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var repo = new KullaniciRepository();
                var kullanici = repo.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);

                if (kullanici == null)
                {
                    XtraMessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                GirisYapanKullanici = kullanici;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Giriş sırasında hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
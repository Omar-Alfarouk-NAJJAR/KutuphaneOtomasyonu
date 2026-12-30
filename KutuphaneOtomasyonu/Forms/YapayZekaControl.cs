using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KutuphaneOtomasyonu.Business;
using KutuphaneOtomasyonu.DataAccess;

namespace KutuphaneOtomasyonu.Forms
{
    public class YapayZekaControl : XtraUserControl
    {
        private readonly KitapRepository _kitapRepo = new KitapRepository();
        private readonly UyeRepository _uyeRepo = new UyeRepository();
        private readonly OduncRepository _oduncRepo = new OduncRepository();
        private readonly OduncService _oduncService = new OduncService();

        private const string ApiKeyAnahtari = "GeminiApiKey";

        private MemoEdit txtSohbet;
        private TextEdit txtSoru, txtApiKey;
        private SimpleButton btnGonder;
        private LabelControl lblApiDurumu;

        public YapayZekaControl()
        {
            InitializeUI();
            ApiKeyYukle();
            MesajEkle("Gemini Asistan", "Merhaba! Kütüphane Yapay Zeka Asistanına hoş geldiniz.\nSol taraftan Gemini API anahtarınızı kaydedip kütüphane hakkında dilediğiniz soruyu sorabilirsiniz.");
        }

        private void InitializeUI()
        {
            Padding = new Padding(15);

            // Sol Panel (Hızlı Komutlar ve API Ayarı)
            var pnlSol = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 300,
                Padding = new Padding(12)
            };

            int y = 14;
            var lblHizli = new LabelControl
            {
                Text = "Hızlı Analiz Komutları",
                Location = new Point(14, y),
                Appearance = { Font = new Font("Segoe UI", 10, FontStyle.Bold) }
            };
            pnlSol.Controls.Add(lblHizli);

            y += 32;
            pnlSol.Controls.Add(HizliButon("Kütüphane Genel Özeti", y, "Kütüphane genel özetini çıkar."));

            y += 44;
            pnlSol.Controls.Add(HizliButon("Gecikmiş Kitap Analizi", y, "Gecikmiş kitapları ve güncel cezaları analiz et."));

            y += 44;
            pnlSol.Controls.Add(HizliButon("Müsait Kitap Önerisi", y, "Kütüphanedeki müsait kitaplardan okuma önerisi yap."));

            y += 44;
            pnlSol.Controls.Add(HizliButon("En Aktif Üyeler", y, "En çok kitap ödünç alan üyeleri analiz et."));

            y += 60;
            var lblApi = new LabelControl
            {
                Text = "Gemini API Anahtarı *:",
                Location = new Point(14, y),
                Appearance = { Font = new Font("Segoe UI", 9, FontStyle.Bold) }
            };
            pnlSol.Controls.Add(lblApi);

            y += 24;
            txtApiKey = new TextEdit
            {
                Location = new Point(14, y),
                Size = new Size(270, 26)
            };
            txtApiKey.Properties.NullText = "Gemini API Key yapıştırın...";
            txtApiKey.Properties.UseSystemPasswordChar = true;
            pnlSol.Controls.Add(txtApiKey);

            y += 34;
            var btnApiKaydet = new SimpleButton
            {
                Text = "Anahtarı Kaydet",
                Location = new Point(14, y),
                Size = new Size(270, 32)
            };
            btnApiKaydet.Click += BtnApiKaydet_Click;
            pnlSol.Controls.Add(btnApiKaydet);

            y += 44;
            lblApiDurumu = new LabelControl
            {
                Location = new Point(14, y),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Width = 270
            };
            pnlSol.Controls.Add(lblApiDurumu);

            // Sağ Panel (Sohbet Alanı)
            var pnlSag = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 0, 0),
                BorderStyle = BorderStyles.NoBorder
            };

            txtSohbet = new MemoEdit
            {
                Dock = DockStyle.Fill
            };
            txtSohbet.Properties.ReadOnly = true;
            txtSohbet.Properties.Appearance.Font = new Font("Segoe UI", 10);
            txtSohbet.Properties.ScrollBars = ScrollBars.Vertical;

            var pnlAlt = new PanelControl
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(0, 10, 0, 0),
                BorderStyle = BorderStyles.NoBorder
            };

            txtSoru = new TextEdit
            {
                Dock = DockStyle.Fill
            };
            txtSoru.Properties.NullText = "Kütüphane hakkında bir soru yazın...";
            txtSoru.Properties.Appearance.Font = new Font("Segoe UI", 10);
            txtSoru.Properties.AutoHeight = false;
            txtSoru.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _ = SoruGonderAsync(txtSoru.Text);
                }
            };

            btnGonder = new SimpleButton
            {
                Text = "Gönder",
                Dock = DockStyle.Right,
                Width = 100
            };
            btnGonder.Click += async (s, e) => await SoruGonderAsync(txtSoru.Text);

            var btnTemizle = new SimpleButton
            {
                Text = "Temizle",
                Dock = DockStyle.Right,
                Width = 90
            };
            btnTemizle.Click += (s, e) => txtSohbet.Text = "";

            pnlAlt.Controls.Add(txtSoru);
            pnlAlt.Controls.Add(btnTemizle);
            pnlAlt.Controls.Add(btnGonder);

            pnlSag.Controls.Add(txtSohbet);
            pnlSag.Controls.Add(pnlAlt);

            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
        }

        private SimpleButton HizliButon(string baslik, int y, string komut)
        {
            var btn = new SimpleButton
            {
                Text = baslik,
                Location = new Point(14, y),
                Size = new Size(270, 36)
            };
            btn.Click += async (s, e) => await SoruGonderAsync(komut);
            return btn;
        }

        private void ApiKeyYukle()
        {
            txtApiKey.Text = ApiKeyGetir();
            DurumuGuncelle();
        }

        private string ApiKeyGetir()
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT Deger FROM Ayarlar WHERE Anahtar = @anahtar", conn))
            {
                cmd.Parameters.AddWithValue("@anahtar", ApiKeyAnahtari);
                var sonuc = cmd.ExecuteScalar();
                return sonuc?.ToString() ?? "";
            }
        }

        private void ApiKeyKaydet(string key)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("INSERT OR REPLACE INTO Ayarlar (Anahtar, Deger) VALUES (@anahtar, @deger)", conn))
            {
                cmd.Parameters.AddWithValue("@anahtar", ApiKeyAnahtari);
                cmd.Parameters.AddWithValue("@deger", key.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        private void BtnApiKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                XtraMessageBox.Show("Lütfen geçerli bir Gemini API anahtarı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApiKeyKaydet(txtApiKey.Text);
            DurumuGuncelle();
            XtraMessageBox.Show("Gemini API anahtarı kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DurumuGuncelle()
        {
            bool kayitli = !string.IsNullOrWhiteSpace(ApiKeyGetir());
            lblApiDurumu.Text = kayitli
                ? "API Durumu: Hazır (Anahtar Kayıtlı)"
                : "API Durumu: Anahtar Girilmedi";
        }

        private void MesajEkle(string gonderen, string mesaj)
        {
            string zaman = DateTime.Now.ToString("HH:mm");
            if (!string.IsNullOrEmpty(txtSohbet.Text))
                txtSohbet.Text += Environment.NewLine + Environment.NewLine;

            txtSohbet.Text += $"[{zaman}] {gonderen}:{Environment.NewLine}{mesaj}";
            txtSohbet.SelectionStart = txtSohbet.Text.Length;
            txtSohbet.ScrollToCaret();
        }

        private async Task SoruGonderAsync(string soru)
        {
            if (string.IsNullOrWhiteSpace(soru) || !btnGonder.Enabled) return;

            string apiKey = ApiKeyGetir();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                XtraMessageBox.Show("Lütfen önce sol taraftan Gemini API anahtarınızı girip kaydediniz.", "API Anahtarı Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApiKey.Focus();
                return;
            }

            string temizSoru = soru.Trim();
            txtSoru.Text = "";
            MesajEkle("Siz", temizSoru);

            btnGonder.Enabled = false;
            btnGonder.Text = "Bekleniyor...";
            try
            {
                string cevap = await GeminiyeSorAsync(apiKey, temizSoru);
                MesajEkle("Gemini Asistan", cevap);
            }
            catch (Exception ex)
            {
                MesajEkle("Hata", $"Gemini API yanıt vermedi:\n{ex.Message}");
            }
            finally
            {
                btnGonder.Text = "Gönder";
                btnGonder.Enabled = true;
                txtSoru.Focus();
            }
        }

        private string KutuphaneBaglamiOlustur()
        {
            var kitaplar = _kitapRepo.GetAll();
            var uyeler = _uyeRepo.GetAll();
            var oduncler = _oduncRepo.GetAll();
            decimal gunlukCeza = _oduncService.GetGunlukCeza();

            var sb = new StringBuilder();
            sb.AppendLine($"Günlük gecikme cezası: {gunlukCeza:0.##} TL");
            sb.AppendLine($"Toplam Kitap Çeşidi: {kitaplar.Count}, Toplam Üye: {uyeler.Count}");
            sb.AppendLine("Kitaplar:");
            foreach (var k in kitaplar)
                sb.AppendLine($"- {k.Baslik} | Yazar: {k.Yazar} | Kategori: {k.KategoriAdi} | Mevcut: {k.MevcutAdet}/{k.StokAdedi}");

            sb.AppendLine("Aktif Ödünçler:");
            foreach (var o in oduncler.Where(x => x.Durum == "Ödünçte"))
                sb.AppendLine($"- Üye: {o.UyeAdSoyad} | Kitap: {o.KitapBaslik} | Son Teslim: {o.SonTeslimTarihi:dd.MM.yyyy} | Gecikme: {o.GecikmeGunuHesapla()} gün");

            return sb.ToString();
        }

        private async Task<string> GeminiyeSorAsync(string apiKey, string soru)
        {
            string[] modeller =
            {
                "gemini-3.8-flash",
                "gemini-2.5-flash-lite",
                "gemini-3.5-flash-lite",
                "gemini-3.6-flash",
                "gemini-3.1-flash-lite"
            };

            string prompt = $"Sen bir kütüphane otomasyonu yapay zeka asistanısın. Aşağıdaki güncel kütüphane verilerine göre kullanıcının sorusunu kısa, net ve Türkçe yanıtla.\n\n{KutuphaneBaglamiOlustur()}\nKullanıcı Sorusu: {soru}";

            string escapedPrompt = prompt
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "")
                .Replace("\n", "\\n");

            string jsonBody = $"{{\"contents\":[{{\"parts\":[{{\"text\":\"{escapedPrompt}\"}}]}}]}}";
            byte[] data = Encoding.UTF8.GetBytes(jsonBody);
            string temizKey = Uri.EscapeDataString(apiKey.Trim());

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string sonHata = "";

            foreach (var model in modeller)
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={temizKey}";
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";

                try
                {
                    var reqStreamTask = request.GetRequestStreamAsync();
                    if (await Task.WhenAny(reqStreamTask, Task.Delay(12000)) != reqStreamTask)
                    {
                        request.Abort();
                        sonHata = $"{model}: Bağlantı zaman aşımına uğradı.";
                        continue;
                    }

                    using (var stream = await reqStreamTask)
                        await stream.WriteAsync(data, 0, data.Length);

                    var respTask = request.GetResponseAsync();
                    if (await Task.WhenAny(respTask, Task.Delay(15000)) != respTask)
                    {
                        request.Abort();
                        sonHata = $"{model}: Sunucu 15 saniye içinde yanıt vermedi.";
                        continue;
                    }

                    using (var response = (HttpWebResponse)await respTask)
                    using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    {
                        string yanit = await reader.ReadToEndAsync();
                        var match = Regex.Match(yanit, "\"text\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
                        if (match.Success)
                            return Regex.Unescape(match.Groups[1].Value);

                        return "Yanıt alınamadı.";
                    }
                }
                catch (WebException ex)
                {
                    string detay = ex.Message;
                    if (ex.Response != null)
                    {
                        using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                            detay = reader.ReadToEnd();
                    }

                    sonHata = $"{model}: {detay}";
                    if (ex.Response is HttpWebResponse resp &&
                        (resp.StatusCode == HttpStatusCode.NotFound ||
                         resp.StatusCode == HttpStatusCode.ServiceUnavailable ||
                         (int)resp.StatusCode == 429))
                    {
                        continue;
                    }

                    throw new Exception(sonHata);
                }
            }

            throw new Exception("Uygun Gemini modeli yanıt vermedi.\n" + sonHata);
        }
    }
}
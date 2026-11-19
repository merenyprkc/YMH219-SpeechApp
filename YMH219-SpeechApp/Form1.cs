using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    // Form sadece arayüzü ve olayları yönetir; okuma işi SesOkuyucu, dinleme işi SesTaniyici sınıfındadır.
    public partial class Form1 : Form
    {
        // Uygulamanın o an hangi işlemi yaptığı. Aynı anda sadece biri aktif olabilir.
        private enum Islem { Beklemede, Okuyor, Duraklatildi, Dinliyor }

        private SesOkuyucu okuyucu;
        private SesTaniyici taniyici;
        private Islem islem = Islem.Beklemede;

        public Form1()
        {
            InitializeComponent();

            try
            {
                okuyucu = new SesOkuyucu();
                okuyucu.OkumaBitti += Okuyucu_OkumaBitti;

                // Yüklü sesleri ComboBox'a doldur
                cmbSes.Items.AddRange(okuyucu.SesleriGetir().ToArray());
                if (cmbSes.Items.Count > 0)
                    cmbSes.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses sentezleyici başlatılamadı. Bilgisayarda ses çıkış cihazı ve yüklü bir ses (voice) olduğundan emin olun.\n\nDetay: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                okuyucu = null;
            }

            try
            {
                taniyici = new SesTaniyici();
                taniyici.MetinTanindi += Taniyici_MetinTanindi;
                taniyici.HataOlustu += Taniyici_HataOlustu;
                taniyici.SeviyeDegisti += Taniyici_SeviyeDegisti;

                // İlk seçenek Windows'un varsayılan mikrofonudur, sonra bulunan mikrofonlar gelir
                cmbMikrofon.Items.Add("Windows varsayılanı");
                cmbMikrofon.Items.AddRange(SesTaniyici.MikrofonlariGetir().ToArray());
                cmbMikrofon.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                // Tanıma modeli yoksa dinleme kapatılır, okuma özelliği çalışmaya devam eder
                MessageBox.Show("Konuşma tanıma kullanılamıyor:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                taniyici = null;
            }

            IslemiAyarla(Islem.Beklemede);
        }

        // Tek yerden hem durum etiketini hem de bütün butonların etkin/pasif durumunu ayarlar.
        // Okuma ve dinleme aynı anda çalışamaz: biri aktifken diğerinin butonu pasif olur.
        private void IslemiAyarla(Islem yeni)
        {
            islem = yeni;
            bool bosta = (yeni == Islem.Beklemede);
            bool okuma = (yeni == Islem.Okuyor || yeni == Islem.Duraklatildi);

            btnBaslat.Enabled = bosta && okuyucu != null;
            btnDuraklat.Enabled = okuma;
            btnDurdur.Enabled = okuma;
            btnDuraklat.Text = (yeni == Islem.Duraklatildi) ? "Devam" : "Duraklat";

            // Hız ve ses sadece okuma yokken değiştirilebilir (sonraki okumada geçerli olur)
            trkHiz.Enabled = bosta && okuyucu != null;
            cmbSes.Enabled = bosta && okuyucu != null;

            cmbMikrofon.Enabled = bosta && taniyici != null;
            if (bosta)
                prgSeviye.Value = 0;

            btnDinle.Enabled = bosta && taniyici != null;
            btnDinlemeyiDurdur.Enabled = (yeni == Islem.Dinliyor);

            switch (yeni)
            {
                case Islem.Okuyor:
                    DurumGoster("Okunuyor...", Color.RoyalBlue);
                    break;
                case Islem.Duraklatildi:
                    DurumGoster("Duraklatıldı", Color.DarkOrange);
                    break;
                case Islem.Dinliyor:
                    DurumGoster("Dinleniyor... (" + taniyici.Dil + ")", Color.Firebrick);
                    break;
                default:
                    DurumGoster("Beklemede", Color.Gray);
                    break;
            }
        }

        // Hangi işlemin aktif olduğunu etiketin yazısı ve rengiyle gösterir
        private void DurumGoster(string yazi, Color renk)
        {
            lblDurum.Text = yazi;
            lblDurum.BackColor = renk;
        }

        // Dinleme sırasında hata olursa (arka plan thread'inden gelir) beklemeye dönülür
        private void Taniyici_HataOlustu(object sender, string mesaj)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Taniyici_HataOlustu(sender, mesaj)));
                return;
            }

            IslemiAyarla(Islem.Beklemede);
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Ses seviyesi mikrofon thread'inden gelir, BeginInvoke ile arayüz thread'ine geçilir
        private void Taniyici_SeviyeDegisti(object sender, int seviye)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                if (islem == Islem.Dinliyor)
                    prgSeviye.Value = Math.Max(0, Math.Min(100, seviye));
            }));
        }

        // Tanınan metin arka plan thread'inden gelir. Arayüz sadece kendi thread'inden
        // güncellenebildiği için BeginInvoke ile arayüz thread'ine geçilir.
        private void Taniyici_MetinTanindi(object sender, string metin)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Taniyici_MetinTanindi(sender, metin)));
                return;
            }

            rtbMetin.AppendText(metin + " ");
        }

        // Başlat: metni okumaya başlar
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            // Dinleme sürerken okuma başlatılamaz
            if (islem != Islem.Beklemede)
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(rtbMetin.Text))
                {
                    MessageBox.Show("Okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                okuyucu.Oku(rtbMetin.Text);
                IslemiAyarla(Islem.Okuyor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin okunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                IslemiAyarla(Islem.Beklemede);
            }
        }

        // Duraklat / Devam: aynı buton iki işi yapar
        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            try
            {
                if (okuyucu.Duraklatildi)
                {
                    okuyucu.Devam();
                    IslemiAyarla(Islem.Okuyor);
                }
                else
                {
                    okuyucu.Duraklat();
                    IslemiAyarla(Islem.Duraklatildi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem yapılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Durdur: okumayı keser. Beklemeye dönüş OkumaBitti olayında yapılır.
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            try
            {
                okuyucu.Durdur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Okuma durdurulamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Temizle: okuma varsa durdurur, metin kutusunu boşaltır
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            try
            {
                if (okuyucu != null && okuyucu.Calisiyor)
                    okuyucu.Durdur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Okuma durdurulamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Zaten boşsa yapılacak bir şey yok
            if (rtbMetin.TextLength > 0)
                rtbMetin.Clear();
        }

        // Hız ayarı (TrackBar): -10 ile 10 arası
        private void trkHiz_Scroll(object sender, EventArgs e)
        {
            try
            {
                okuyucu.Hiz = trkHiz.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hız ayarlanamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ses seçimi (ComboBox)
        private void cmbSes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSes.SelectedItem != null)
                    okuyucu.SesSec(cmbSes.SelectedItem.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses seçilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Metin alanındaki (dikte edilen) metni .txt dosyasına kaydeder
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbMetin.Text))
            {
                MessageBox.Show("Kaydedilecek bir metin yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var pencere = new SaveFileDialog())
                {
                    pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                    pencere.FileName = "metin.txt";
                    if (pencere.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(pencere.FileName, rtbMetin.Text, Encoding.UTF8);
                        MessageBox.Show("Metin kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Dinlemeyi Başlat: mikrofonu dinleyip konuşulanı metin alanına yazar
        private void btnDinle_Click(object sender, EventArgs e)
        {
            // Okuma sürerken dinleme başlatılamaz
            if (islem != Islem.Beklemede)
                return;

            try
            {
                // 0. seçenek "Windows varsayılanı" (-1), diğerleri cihaz numarasıdır
                taniyici.MikrofonNo = cmbMikrofon.SelectedIndex - 1;
                taniyici.Baslat();
                IslemiAyarla(Islem.Dinliyor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dinleme başlatılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                IslemiAyarla(Islem.Beklemede);
            }
        }

        // Dinlemeyi Durdur
        private void btnDinlemeyiDurdur_Click(object sender, EventArgs e)
        {
            try
            {
                taniyici.Durdur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dinleme durdurulamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            IslemiAyarla(Islem.Beklemede);
        }

        // Okuma bitince (ya da durdurulunca) beklemeye dönülür.
        // Olay başka bir thread'den gelebileceği için arayüze dokunmadan önce
        // InvokeRequired kontrolü yapılır; arayüz sadece kendi thread'inden güncellenebilir.
        private void Okuyucu_OkumaBitti(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Okuyucu_OkumaBitti(sender, e)));
                return;
            }

            IslemiAyarla(Islem.Beklemede);
        }

        // Form kapanırken okuma/dinleme varsa durdurulur ve kaynaklar serbest bırakılır
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (okuyucu != null)
                {
                    okuyucu.OkumaBitti -= Okuyucu_OkumaBitti;
                    okuyucu.Dispose();
                    okuyucu = null;
                }

                if (taniyici != null)
                {
                    taniyici.MetinTanindi -= Taniyici_MetinTanindi;
                    taniyici.HataOlustu -= Taniyici_HataOlustu;
                    taniyici.SeviyeDegisti -= Taniyici_SeviyeDegisti;
                    taniyici.Dispose();
                    taniyici = null;
                }
            }
            catch (Exception)
            {
                // Kapanırken oluşan hata kullanıcıya gösterilmez, uygulama zaten kapanıyor
            }
        }
    }
}

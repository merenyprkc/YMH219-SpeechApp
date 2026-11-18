using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    // Form sadece arayüzü ve olayları yönetir; okuma işi SesOkuyucu sınıfındadır.
    public partial class Form1 : Form
    {
        private SesOkuyucu okuyucu;
        private SesTaniyici taniyici;

        public Form1()
        {
            InitializeComponent();

            try
            {
                okuyucu = new SesOkuyucu();
                okuyucu.OkumaBitti += Okuyucu_OkumaBitti;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses sentezleyici başlatılamadı. Bilgisayarda ses çıkış cihazı ve yüklü bir ses (voice) olduğundan emin olun.\n\nDetay: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnBaslat.Enabled = false;
            }

            try
            {
                taniyici = new SesTaniyici();
                taniyici.MetinTanindi += Taniyici_MetinTanindi;
                taniyici.HataOlustu += Taniyici_HataOlustu;
            }
            catch (Exception ex)
            {
                // Tanıma dili yoksa dinleme butonu kapatılır, okuma özelliği çalışmaya devam eder
                MessageBox.Show("Konuşma tanıma kullanılamıyor:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnDinle.Enabled = false;
                taniyici = null;
            }
        }

        // Dinleme sırasında hata olursa (arka plan thread'inden gelir) butonlar eski haline döner
        private void Taniyici_HataOlustu(object sender, string mesaj)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Taniyici_HataOlustu(sender, mesaj)));
                return;
            }

            btnDinle.Enabled = true;
            btnDinlemeyiDurdur.Enabled = false;
            DurumGoster("Beklemede", Color.Gray);
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            try
            {
                if (string.IsNullOrWhiteSpace(rtbMetin.Text))
                {
                    MessageBox.Show("Okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                okuyucu.Oku(rtbMetin.Text);
                ButonDurumlariniAyarla(okuyor: true);
                DurumGoster("Okunuyor...", Color.RoyalBlue);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin okunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ButonDurumlariniAyarla(okuyor: false);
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
                    btnDuraklat.Text = "Duraklat";
                    DurumGoster("Okunuyor...", Color.RoyalBlue);
                }
                else
                {
                    okuyucu.Duraklat();
                    btnDuraklat.Text = "Devam";
                    DurumGoster("Duraklatıldı", Color.DarkOrange);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem yapılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Durdur: okumayı keser. Buton durumları OkumaBitti olayında sıfırlanır.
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
            rtbMetin.Clear();
        }

        // Dinlemeyi Başlat: mikrofonu dinleyip konuşulanı metin alanına yazar
        private void btnDinle_Click(object sender, EventArgs e)
        {
            try
            {
                taniyici.Baslat();
                btnDinle.Enabled = false;
                btnDinlemeyiDurdur.Enabled = true;
                DurumGoster("Dinleniyor... (" + taniyici.Dil + ")", Color.Firebrick);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dinleme başlatılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            btnDinle.Enabled = true;
            btnDinlemeyiDurdur.Enabled = false;
            DurumGoster("Beklemede", Color.Gray);
        }

        // Okuma bitince (ya da durdurulunca) butonlar ve durum etiketi eski haline döner.
        // Olay başka bir thread'den gelebileceği için arayüze dokunmadan önce
        // InvokeRequired kontrolü yapılır; arayüz sadece kendi thread'inden güncellenebilir.
        private void Okuyucu_OkumaBitti(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Okuyucu_OkumaBitti(sender, e)));
                return;
            }

            ButonDurumlariniAyarla(okuyor: false);
            DurumGoster("Beklemede", Color.Gray);
        }

        // Hangi işlemin aktif olduğunu etiketin yazısı ve rengiyle gösterir
        private void DurumGoster(string yazi, Color renk)
        {
            lblDurum.Text = yazi;
            lblDurum.BackColor = renk;
        }

        private void ButonDurumlariniAyarla(bool okuyor)
        {
            btnBaslat.Enabled = !okuyor;
            btnDuraklat.Enabled = okuyor;
            btnDurdur.Enabled = okuyor;
            btnDuraklat.Text = "Duraklat";
        }

        // Form kapanırken okuma varsa durdurulur ve kaynaklar serbest bırakılır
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

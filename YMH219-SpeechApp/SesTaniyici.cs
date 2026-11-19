using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NAudio.Wave;
using Vosk;

namespace YMH219_SpeechApp
{
    // Mikrofondan konuşmayı metne çeviren sınıf (Speech-to-Text).
    // Tanıma için Vosk (çevrimdışı, Türkçe modeli ile), mikrofon için NAudio kullanılır.
    // Form bu sınıfı kullanır, tanıma ile ilgili işler sadece burada yapılır.
    public class SesTaniyici : IDisposable
    {
        // Vosk modelinin klasörü: exe'nin yanındaki "model" klasörü
        private static readonly string ModelKlasoru =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model");

        private readonly Model model;
        private VoskRecognizer tanimaci;
        private WaveInEvent mikrofon;
        private readonly object kilit = new object();

        // Kullanılan tanıma dili
        public string Dil { get { return "tr-TR"; } }

        // Kullanılacak mikrofon numarası. -1: Windows'ta varsayılan olarak seçili mikrofon
        public int MikrofonNo { get; set; } = -1;

        // Bu dinleme oturumunda metin tanındı mı, ve duyulan en yüksek ses seviyesi (0-32767)
        private bool metinTanindiMi;
        private int enYuksekSeviye;

        // Mikrofondan gelen ses seviyesi (0-100). Kullanıcı mikrofonun çalıştığını görsün diye.
        public event EventHandler<int> SeviyeDegisti;

        // Bir cümle tanındığında tanınan metni form'a iletir
        public event EventHandler<string> MetinTanindi;

        // Bilgisayardaki mikrofonların adlarını döndürür
        public static List<string> MikrofonlariGetir()
        {
            var adlar = new List<string>();
            for (int i = 0; i < WaveInEvent.DeviceCount; i++)
                adlar.Add(WaveInEvent.GetCapabilities(i).ProductName);
            return adlar;
        }

        // Dinleme sırasında hata olursa (örn. mikrofon çıkarılırsa) form'a haber verir
        public event EventHandler<string> HataOlustu;

        public SesTaniyici()
        {
            // Model dosyaları yoksa kullanıcıya ne yapması gerektiği söylenir
            if (!Directory.Exists(ModelKlasoru) ||
                (!File.Exists(Path.Combine(ModelKlasoru, "final.mdl")) &&
                 !Directory.Exists(Path.Combine(ModelKlasoru, "am"))))
            {
                throw new InvalidOperationException(
                    "Türkçe konuşma tanıma modeli bulunamadı. Beklenen klasör:\n" + ModelKlasoru +
                    "\n\nREADME'deki adımlara göre Vosk Türkçe modelini indirip 'model' klasörüne çıkarın.");
            }

            Vosk.Vosk.SetLogLevel(-1); // Vosk'un konsol günlüklerini kapat
            model = new Model(ModelKlasoru);
        }

        // Varsayılan mikrofonu açar ve dinlemeye başlar
        public void Baslat()
        {
            if (mikrofon != null)
            {
                // Önceki dinleme henüz tamamen kapanmamış
                throw new InvalidOperationException("Önceki dinleme henüz kapanıyor, bir saniye sonra tekrar deneyin.");
            }

            if (WaveInEvent.DeviceCount == 0)
            {
                throw new InvalidOperationException(
                    "Mikrofon bulunamadı. Bir mikrofon bağlı ve Windows'ta varsayılan cihaz olarak seçili olduğundan emin olun.");
            }

            try
            {
                // Vosk 16 kHz, 16 bit, tek kanal ses bekler
                tanimaci = new VoskRecognizer(model, 16000.0f);
                metinTanindiMi = false;
                enYuksekSeviye = 0;
                mikrofon = new WaveInEvent();
                mikrofon.DeviceNumber = MikrofonNo;
                mikrofon.WaveFormat = new WaveFormat(16000, 16, 1);
                mikrofon.DataAvailable += Mikrofon_DataAvailable;
                mikrofon.RecordingStopped += Mikrofon_RecordingStopped;
                mikrofon.StartRecording();
            }
            catch (UnauthorizedAccessException)
            {
                Temizle();
                throw new InvalidOperationException(
                    "Mikrofona erişim engellendi. Windows Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünden uygulamalara izin verin.");
            }
            catch (Exception ex)
            {
                Temizle();
                throw new InvalidOperationException(
                    "Mikrofon açılamadı. Başka bir uygulama kullanıyor olabilir veya erişim izni yok.\nDetay: " + ex.Message);
            }
        }

        // Dinlemeyi durdurur. Kalan ses Mikrofon_RecordingStopped içinde işlenir.
        public void Durdur()
        {
            if (mikrofon != null)
                mikrofon.StopRecording();
        }

        // Mikrofondan ses geldikçe bu olay NAudio'nun kendi thread'inden çalışır,
        // o yüzden arayüze doğrudan dokunulmaz; metin form'a olay ile iletilir
        // ve orada BeginInvoke kullanılır.
        private void Mikrofon_DataAvailable(object sender, WaveInEventArgs e)
        {
            // Bu bloktaki sesin en yüksek genliği bulunur (16 bit örnekler)
            int tepe = 0;
            for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
            {
                int deger = Math.Abs((int)BitConverter.ToInt16(e.Buffer, i));
                if (deger > tepe) tepe = deger;
            }
            if (tepe > enYuksekSeviye) enYuksekSeviye = tepe;
            SeviyeDegisti?.Invoke(this, Math.Min(100, tepe * 100 / 12000));

            string sonuc = null;

            // Kilit: ana thread tanıyıcıyı kapatırken bu thread onu kullanmasın
            lock (kilit)
            {
                if (tanimaci == null)
                    return;

                // true dönerse bir cümle bitmiştir ve sonuç hazırdır
                if (tanimaci.AcceptWaveform(e.Buffer, e.BytesRecorded))
                    sonuc = tanimaci.Result();
            }

            if (sonuc != null)
                MetniGonder(sonuc);
        }

        // Dinleme durunca (ya da hata olursa) kalan sesi işleyip kaynakları kapatır
        private void Mikrofon_RecordingStopped(object sender, StoppedEventArgs e)
        {
            try
            {
                string sonuc = null;
                lock (kilit)
                {
                    if (tanimaci != null)
                        sonuc = tanimaci.FinalResult();
                }
                if (sonuc != null)
                    MetniGonder(sonuc);
            }
            finally
            {
                Temizle();
            }

            SeviyeDegisti?.Invoke(this, 0);

            if (e.Exception != null)
                HataOlustu?.Invoke(this, "Dinleme sırasında hata oluştu: " + e.Exception.Message);
            else if (!metinTanindiMi && enYuksekSeviye < 800)
                HataOlustu?.Invoke(this,
                    "Mikrofondan ses algılanamadı.\n\n" +
                    "* Doğru mikrofonun seçili olduğunu ve sesinin kapalı (mute) olmadığını kontrol edin.\n" +
                    "* Windows Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünde masaüstü uygulamalarına izin verin.");
        }

        // Vosk sonucu {"text" : "merhaba dünya"} biçiminde gelir; metin kısmı alınır
        private void MetniGonder(string json)
        {
            Match m = Regex.Match(json ?? "", "\"text\"\\s*:\\s*\"(.*?)\"");
            if (m.Success && !string.IsNullOrWhiteSpace(m.Groups[1].Value))
            {
                metinTanindiMi = true;
                MetinTanindi?.Invoke(this, m.Groups[1].Value);
            }
        }

        private void Temizle()
        {
            // Önce mikrofon kapatılır (ses akışı durur), sonra tanıyıcı serbest bırakılır.
            // Mikrofon kilit dışında kapatılır, çünkü kapanırken ses thread'i kilidi bekliyor olabilir.
            var eskiMikrofon = mikrofon;
            mikrofon = null;
            if (eskiMikrofon != null)
            {
                eskiMikrofon.DataAvailable -= Mikrofon_DataAvailable;
                eskiMikrofon.RecordingStopped -= Mikrofon_RecordingStopped;
                eskiMikrofon.Dispose();
            }

            lock (kilit)
            {
                if (tanimaci != null)
                {
                    tanimaci.Dispose();
                    tanimaci = null;
                }
            }
        }

        public void Dispose()
        {
            Temizle();
            model.Dispose();
        }
    }
}

using System;
using System.Linq;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    // Mikrofondan konuşmayı metne çeviren sınıf (Speech-to-Text).
    // Form bu sınıfı kullanır, SpeechRecognitionEngine ile ilgili işler sadece burada yapılır.
    public class SesTaniyici : IDisposable
    {
        private readonly SpeechRecognitionEngine motor;

        // Kullanılan tanıma dilinin adı (örn. tr-TR, en-US)
        public string Dil { get; private set; }

        // Bir cümle tanındığında tanınan metni form'a iletir
        public event EventHandler<string> MetinTanindi;

        // Dinleme sırasında hata olursa (örn. mikrofon çıkarılırsa) form'a haber verir
        public event EventHandler<string> HataOlustu;

        public SesTaniyici()
        {
            // Windows'ta yüklü konuşma tanıma dillerine bakılır
            var yuklu = SpeechRecognitionEngine.InstalledRecognizers();
            if (yuklu.Count == 0)
            {
                throw new InvalidOperationException(
                    "Bilgisayarda yüklü bir konuşma tanıma dili bulunamadı. " +
                    "Windows Ayarlar > Zaman ve dil > Konuşma bölümünden bir dil ekleyin.");
            }

            // Önce Türkçe, yoksa İngilizce, o da yoksa yüklü olan ilk dil seçilir
            RecognizerInfo secilen =
                yuklu.FirstOrDefault(r => r.Culture.Name == "tr-TR") ??
                yuklu.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en") ??
                yuklu[0];

            Dil = secilen.Culture.Name;
            motor = new SpeechRecognitionEngine(secilen);

            // DictationGrammar: serbest konuşmayı (dikte) tanımak için hazır dil bilgisi
            motor.LoadGrammar(new DictationGrammar());
            motor.SpeechRecognized += Motor_SpeechRecognized;
            motor.RecognizeCompleted += Motor_RecognizeCompleted;
        }

        // Varsayılan mikrofonu girdi olarak ayarlar ve dinlemeye başlar
        public void Baslat()
        {
            try
            {
                motor.SetInputToDefaultAudioDevice();
                motor.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (UnauthorizedAccessException)
            {
                throw new InvalidOperationException(
                    "Mikrofona erişim engellendi. Windows Ayarlar > Gizlilik > Mikrofon bölümünden uygulamalara izin verin.");
            }
            catch (InvalidOperationException)
            {
                // Varsayılan ses girişi (mikrofon) bulunamadığında bu hata fırlatılır
                throw new InvalidOperationException(
                    "Mikrofon bulunamadı. Bir mikrofon bağlı ve varsayılan cihaz olarak seçili olduğundan emin olun.");
            }
        }

        // Dinlemeyi durdurur
        public void Durdur()
        {
            motor.RecognizeAsyncCancel();
        }

        // Bu olay arka plan thread'inden gelir, o yüzden arayüze doğrudan dokunulmaz;
        // metin form'a olay ile iletilir ve orada BeginInvoke kullanılır.
        private void Motor_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(e.Result.Text))
                MetinTanindi?.Invoke(this, e.Result.Text);
        }

        // Dinleme hata ile biterse (iptal edilmesi hata sayılmaz) form'a bildirilir
        private void Motor_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            if (e.Error != null)
                HataOlustu?.Invoke(this, "Dinleme sırasında hata oluştu: " + e.Error.Message);
        }

        public void Dispose()
        {
            motor.SpeechRecognized -= Motor_SpeechRecognized;
            motor.RecognizeCompleted -= Motor_RecognizeCompleted;
            motor.RecognizeAsyncCancel();
            motor.Dispose();
        }
    }
}

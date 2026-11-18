using System;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    // Mikrofondan konuşmayı metne çeviren sınıf (Speech-to-Text).
    // Form bu sınıfı kullanır, SpeechRecognitionEngine ile ilgili işler sadece burada yapılır.
    public class SesTaniyici : IDisposable
    {
        private readonly SpeechRecognitionEngine motor;

        // Bir cümle tanındığında tanınan metni form'a iletir
        public event EventHandler<string> MetinTanindi;

        public SesTaniyici()
        {
            motor = new SpeechRecognitionEngine();

            // DictationGrammar: serbest konuşmayı (dikte) tanımak için hazır dil bilgisi
            motor.LoadGrammar(new DictationGrammar());
            motor.SpeechRecognized += Motor_SpeechRecognized;
        }

        // Varsayılan mikrofonu girdi olarak ayarlar ve dinlemeye başlar
        public void Baslat()
        {
            motor.SetInputToDefaultAudioDevice();
            motor.RecognizeAsync(RecognizeMode.Multiple);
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

        public void Dispose()
        {
            motor.SpeechRecognized -= Motor_SpeechRecognized;
            motor.RecognizeAsyncCancel();
            motor.Dispose();
        }
    }
}

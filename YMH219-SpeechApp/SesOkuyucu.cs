using System;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    // Metni sesli okuyan sınıf (Text-to-Speech). Form bu sınıfı kullanır,
    // SpeechSynthesizer ile ilgili işler sadece burada yapılır.
    public class SesOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici;

        // Okuma bittiğinde (ya da iptal edildiğinde) form'a haber vermek için
        public event EventHandler OkumaBitti;

        public SesOkuyucu()
        {
            sentezleyici = new SpeechSynthesizer();
            sentezleyici.SetOutputToDefaultAudioDevice();
            sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
        }

        // Okuma şu an duraklatılmış mı?
        public bool Duraklatildi
        {
            get { return sentezleyici.State == SynthesizerState.Paused; }
        }

        // Okuma sürüyor mu? (duraklatılmış olsa bile true döner)
        public bool Calisiyor
        {
            get { return sentezleyici.State != SynthesizerState.Ready; }
        }

        // Metni arka planda (arayüzü kilitlemeden) okumaya başlar
        public void Oku(string metin)
        {
            sentezleyici.SpeakAsync(metin);
        }

        public void Duraklat()
        {
            if (sentezleyici.State == SynthesizerState.Speaking)
                sentezleyici.Pause();
        }

        public void Devam()
        {
            if (sentezleyici.State == SynthesizerState.Paused)
                sentezleyici.Resume();
        }

        // Okumayı tamamen durdurur
        public void Durdur()
        {
            // Duraklatılmış haldeyken iptal etmeden önce devam ettirmek gerekir
            if (sentezleyici.State == SynthesizerState.Paused)
                sentezleyici.Resume();
            sentezleyici.SpeakAsyncCancelAll();
        }

        private void Sentezleyici_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            OkumaBitti?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            sentezleyici.SpeakCompleted -= Sentezleyici_SpeakCompleted;
            if (sentezleyici.State != SynthesizerState.Ready)
            {
                Durdur();
            }
            sentezleyici.Dispose();
        }
    }
}

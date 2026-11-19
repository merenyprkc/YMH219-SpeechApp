using System;
using System.Collections.Generic;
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

        // Okuma hızı: -10 (en yavaş) ile 10 (en hızlı) arası, 0 normal hızdır
        public int Hiz
        {
            get { return sentezleyici.Rate; }
            set { sentezleyici.Rate = value; }
        }

        // Bilgisayarda yüklü ve kullanılabilir seslerin adlarını döndürür
        public List<string> SesleriGetir()
        {
            var adlar = new List<string>();
            foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
            {
                if (ses.Enabled)
                    adlar.Add(ses.VoiceInfo.Name);
            }
            return adlar;
        }

        // Adı verilen sesi seçer (sonraki okumalarda kullanılır)
        public void SesSec(string ad)
        {
            sentezleyici.SelectVoice(ad);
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

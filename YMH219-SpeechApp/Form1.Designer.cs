namespace YMH219_SpeechApp
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMetin = new System.Windows.Forms.Label();
            this.rtbMetin = new System.Windows.Forms.RichTextBox();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnDuraklat = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnDinle = new System.Windows.Forms.Button();
            this.btnDinlemeyiDurdur = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblMetin
            //
            this.lblMetin.AutoSize = true;
            this.lblMetin.Location = new System.Drawing.Point(12, 12);
            this.lblMetin.Name = "lblMetin";
            this.lblMetin.Size = new System.Drawing.Size(103, 16);
            this.lblMetin.Text = "Metin:";
            //
            // rtbMetin
            //
            this.rtbMetin.Location = new System.Drawing.Point(12, 34);
            this.rtbMetin.Name = "rtbMetin";
            this.rtbMetin.Size = new System.Drawing.Size(560, 240);
            this.rtbMetin.TabIndex = 0;
            this.rtbMetin.Text = "";
            //
            // btnBaslat
            //
            this.btnBaslat.Location = new System.Drawing.Point(12, 288);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(120, 34);
            this.btnBaslat.TabIndex = 1;
            this.btnBaslat.Text = "Başlat";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            //
            // btnDuraklat
            //
            this.btnDuraklat.Enabled = false;
            this.btnDuraklat.Location = new System.Drawing.Point(142, 288);
            this.btnDuraklat.Name = "btnDuraklat";
            this.btnDuraklat.Size = new System.Drawing.Size(120, 34);
            this.btnDuraklat.TabIndex = 2;
            this.btnDuraklat.Text = "Duraklat";
            this.btnDuraklat.UseVisualStyleBackColor = true;
            this.btnDuraklat.Click += new System.EventHandler(this.btnDuraklat_Click);
            //
            // btnDurdur
            //
            this.btnDurdur.Enabled = false;
            this.btnDurdur.Location = new System.Drawing.Point(272, 288);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(120, 34);
            this.btnDurdur.TabIndex = 3;
            this.btnDurdur.Text = "Durdur";
            this.btnDurdur.UseVisualStyleBackColor = true;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(402, 288);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(120, 34);
            this.btnTemizle.TabIndex = 4;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // btnDinle
            //
            this.btnDinle.Location = new System.Drawing.Point(12, 332);
            this.btnDinle.Name = "btnDinle";
            this.btnDinle.Size = new System.Drawing.Size(160, 34);
            this.btnDinle.TabIndex = 5;
            this.btnDinle.Text = "Dinlemeyi Başlat";
            this.btnDinle.UseVisualStyleBackColor = true;
            this.btnDinle.Click += new System.EventHandler(this.btnDinle_Click);
            //
            // btnDinlemeyiDurdur
            //
            this.btnDinlemeyiDurdur.Enabled = false;
            this.btnDinlemeyiDurdur.Location = new System.Drawing.Point(182, 332);
            this.btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            this.btnDinlemeyiDurdur.Size = new System.Drawing.Size(160, 34);
            this.btnDinlemeyiDurdur.TabIndex = 6;
            this.btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
            this.btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
            this.btnDinlemeyiDurdur.Click += new System.EventHandler(this.btnDinlemeyiDurdur_Click);
            //
            // lblDurum
            //
            this.lblDurum.BackColor = System.Drawing.Color.Gray;
            this.lblDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(12, 382);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(560, 36);
            this.lblDurum.Text = "Beklemede";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Form1
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 434);
            this.Controls.Add(this.lblMetin);
            this.Controls.Add(this.rtbMetin);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.btnDuraklat);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnDinle);
            this.Controls.Add(this.btnDinlemeyiDurdur);
            this.Controls.Add(this.lblDurum);
            this.Name = "Form1";
            this.Text = "Konuşma Uygulaması";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMetin;
        private System.Windows.Forms.RichTextBox rtbMetin;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnDinle;
        private System.Windows.Forms.Button btnDinlemeyiDurdur;
        private System.Windows.Forms.Label lblDurum;
    }
}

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
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lblHiz = new System.Windows.Forms.Label();
            this.trkHiz = new System.Windows.Forms.TrackBar();
            this.lblSes = new System.Windows.Forms.Label();
            this.cmbSes = new System.Windows.Forms.ComboBox();
            this.lblMikrofon = new System.Windows.Forms.Label();
            this.cmbMikrofon = new System.Windows.Forms.ComboBox();
            this.prgSeviye = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.trkHiz)).BeginInit();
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
            this.rtbMetin.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.rtbMetin.Name = "rtbMetin";
            this.rtbMetin.Size = new System.Drawing.Size(560, 240);
            this.rtbMetin.TabIndex = 0;
            this.rtbMetin.Text = "";
            //
            // btnBaslat
            //
            this.btnBaslat.Location = new System.Drawing.Point(12, 288);
            this.btnBaslat.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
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
            this.btnDuraklat.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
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
            this.btnDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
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
            this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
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
            this.btnDinle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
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
            this.btnDinlemeyiDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            this.btnDinlemeyiDurdur.Size = new System.Drawing.Size(160, 34);
            this.btnDinlemeyiDurdur.TabIndex = 6;
            this.btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
            this.btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
            this.btnDinlemeyiDurdur.Click += new System.EventHandler(this.btnDinlemeyiDurdur_Click);
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(352, 332);
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(170, 34);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "Metni .txt Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // lblHiz
            //
            this.lblHiz.AutoSize = true;
            this.lblHiz.Location = new System.Drawing.Point(12, 388);
            this.lblHiz.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblHiz.Name = "lblHiz";
            this.lblHiz.Text = "Okuma hızı:";
            //
            // trkHiz
            //
            this.trkHiz.LargeChange = 2;
            this.trkHiz.Location = new System.Drawing.Point(90, 380);
            this.trkHiz.Maximum = 10;
            this.trkHiz.Minimum = -10;
            this.trkHiz.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.trkHiz.Name = "trkHiz";
            this.trkHiz.Size = new System.Drawing.Size(190, 45);
            this.trkHiz.TabIndex = 8;
            this.trkHiz.Scroll += new System.EventHandler(this.trkHiz_Scroll);
            //
            // lblSes
            //
            this.lblSes.AutoSize = true;
            this.lblSes.Location = new System.Drawing.Point(300, 388);
            this.lblSes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.lblSes.Name = "lblSes";
            this.lblSes.Text = "Ses:";
            //
            // cmbSes
            //
            this.cmbSes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSes.Location = new System.Drawing.Point(340, 385);
            this.cmbSes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.cmbSes.Name = "cmbSes";
            this.cmbSes.Size = new System.Drawing.Size(232, 24);
            this.cmbSes.TabIndex = 9;
            this.cmbSes.SelectedIndexChanged += new System.EventHandler(this.cmbSes_SelectedIndexChanged);
            //
            // lblMikrofon
            //
            this.lblMikrofon.AutoSize = true;
            this.lblMikrofon.Location = new System.Drawing.Point(12, 436);
            this.lblMikrofon.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblMikrofon.Name = "lblMikrofon";
            this.lblMikrofon.Text = "Mikrofon:";
            //
            // cmbMikrofon
            //
            this.cmbMikrofon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMikrofon.Location = new System.Drawing.Point(90, 433);
            this.cmbMikrofon.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.cmbMikrofon.Name = "cmbMikrofon";
            this.cmbMikrofon.Size = new System.Drawing.Size(300, 24);
            this.cmbMikrofon.TabIndex = 10;
            //
            // prgSeviye
            //
            this.prgSeviye.Location = new System.Drawing.Point(402, 433);
            this.prgSeviye.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.prgSeviye.Name = "prgSeviye";
            this.prgSeviye.Size = new System.Drawing.Size(170, 24);
            this.prgSeviye.TabIndex = 11;
            //
            // lblDurum
            //
            this.lblDurum.BackColor = System.Drawing.Color.Gray;
            this.lblDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(12, 478);
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(560, 36);
            this.lblDurum.Text = "Beklemede";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Form1
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 526);
            this.Controls.Add(this.lblMetin);
            this.Controls.Add(this.rtbMetin);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.btnDuraklat);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnDinle);
            this.Controls.Add(this.btnDinlemeyiDurdur);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.lblHiz);
            this.Controls.Add(this.trkHiz);
            this.Controls.Add(this.lblSes);
            this.Controls.Add(this.cmbSes);
            this.Controls.Add(this.lblMikrofon);
            this.Controls.Add(this.cmbMikrofon);
            this.Controls.Add(this.prgSeviye);
            this.Controls.Add(this.lblDurum);
            this.MinimumSize = new System.Drawing.Size(616, 566);
            this.Name = "Form1";
            this.Text = "Konuşma Uygulaması";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.trkHiz)).EndInit();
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
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.TrackBar trkHiz;
        private System.Windows.Forms.Label lblSes;
        private System.Windows.Forms.ComboBox cmbSes;
        private System.Windows.Forms.Label lblMikrofon;
        private System.Windows.Forms.ComboBox cmbMikrofon;
        private System.Windows.Forms.ProgressBar prgSeviye;
    }
}

namespace SohbetUygulamasi
{
    partial class BaslangicFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.btnSunucu = new System.Windows.Forms.Button();
            this.btnIstemci = new System.Windows.Forms.Button();
            this.lblIpBaslik = new System.Windows.Forms.Label();
            this.lblIpler = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblBaslik.Location = new System.Drawing.Point(22, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Sohbet Uygulaması";
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblAciklama.Location = new System.Drawing.Point(26, 62);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(408, 44);
            this.lblAciklama.TabIndex = 1;
            this.lblAciklama.Text = "TCP/IP ile çalışan istemci-sunucu sohbet uygulaması. Önce sunucuyu başlatın, sonra bir veya birden fazla istemci penceresi açın.";
            this.btnSunucu.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnSunucu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSunucu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSunucu.FlatAppearance.BorderSize = 0;
            this.btnSunucu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSunucu.ForeColor = System.Drawing.Color.White;
            this.btnSunucu.Location = new System.Drawing.Point(26, 116);
            this.btnSunucu.Name = "btnSunucu";
            this.btnSunucu.Size = new System.Drawing.Size(408, 48);
            this.btnSunucu.TabIndex = 2;
            this.btnSunucu.Text = "Sunucu Penceresini Aç";
            this.btnSunucu.UseVisualStyleBackColor = false;
            this.btnIstemci.BackColor = System.Drawing.Color.FromArgb(52, 120, 246);
            this.btnIstemci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIstemci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIstemci.FlatAppearance.BorderSize = 0;
            this.btnIstemci.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIstemci.ForeColor = System.Drawing.Color.White;
            this.btnIstemci.Location = new System.Drawing.Point(26, 174);
            this.btnIstemci.Name = "btnIstemci";
            this.btnIstemci.Size = new System.Drawing.Size(408, 48);
            this.btnIstemci.TabIndex = 3;
            this.btnIstemci.Text = "Yeni İstemci Penceresi Aç";
            this.btnIstemci.UseVisualStyleBackColor = false;
            this.lblIpBaslik.AutoSize = true;
            this.lblIpBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblIpBaslik.Location = new System.Drawing.Point(26, 240);
            this.lblIpBaslik.Name = "lblIpBaslik";
            this.lblIpBaslik.TabIndex = 4;
            this.lblIpBaslik.Text = "Başka bilgisayardan bağlanmak için bu bilgisayarın IP adresi:";
            this.lblIpler.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblIpler.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblIpler.Location = new System.Drawing.Point(26, 264);
            this.lblIpler.Name = "lblIpler";
            this.lblIpler.Size = new System.Drawing.Size(408, 46);
            this.lblIpler.TabIndex = 5;
            this.lblIpler.Text = "127.0.0.1";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(460, 320);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.btnSunucu);
            this.Controls.Add(this.btnIstemci);
            this.Controls.Add(this.lblIpBaslik);
            this.Controls.Add(this.lblIpler);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BaslangicFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sohbet Uygulaması";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button btnSunucu;
        private System.Windows.Forms.Button btnIstemci;
        private System.Windows.Forms.Label lblIpBaslik;
        private System.Windows.Forms.Label lblIpler;
    }
}

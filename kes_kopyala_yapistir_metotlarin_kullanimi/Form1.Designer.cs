namespace kes_kopyala_yapistir_metotlarin_kullanimi
{
    partial class Form1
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

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnKes = new System.Windows.Forms.Button();
            this.btnKopyala = new System.Windows.Forms.Button();
            this.btnYapistir = new System.Windows.Forms.Button();
            this.btnTumunuSil = new System.Windows.Forms.Button();
            this.btnGeriAl = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 20);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(250, 240);
            this.textBox1.TabIndex = 0;
            // 
            // btnKes
            // 
            this.btnKes.Location = new System.Drawing.Point(290, 20);
            this.btnKes.Name = "btnKes";
            this.btnKes.Size = new System.Drawing.Size(120, 40);
            this.btnKes.TabIndex = 1;
            this.btnKes.Text = "Kes";
            this.btnKes.UseVisualStyleBackColor = true;
            // 
            // btnKopyala
            // 
            this.btnKopyala.Location = new System.Drawing.Point(290, 70);
            this.btnKopyala.Name = "btnKopyala";
            this.btnKopyala.Size = new System.Drawing.Size(120, 40);
            this.btnKopyala.TabIndex = 2;
            this.btnKopyala.Text = "Kopyala";
            this.btnKopyala.UseVisualStyleBackColor = true;
            this.btnKopyala.Click += new System.EventHandler(this.btnKopyala_Click);
            // 
            // btnYapistir
            // 
            this.btnYapistir.Location = new System.Drawing.Point(290, 120);
            this.btnYapistir.Name = "btnYapistir";
            this.btnYapistir.Size = new System.Drawing.Size(120, 40);
            this.btnYapistir.TabIndex = 3;
            this.btnYapistir.Text = "Yapıştır";
            this.btnYapistir.UseVisualStyleBackColor = true;
            this.btnYapistir.Click += new System.EventHandler(this.btnYapistir_Click);
            // 
            // btnTumunuSil
            // 
            this.btnTumunuSil.Location = new System.Drawing.Point(290, 170);
            this.btnTumunuSil.Name = "btnTumunuSil";
            this.btnTumunuSil.Size = new System.Drawing.Size(120, 40);
            this.btnTumunuSil.TabIndex = 4;
            this.btnTumunuSil.Text = "Tümünü Sil";
            this.btnTumunuSil.UseVisualStyleBackColor = true;
            this.btnTumunuSil.Click += new System.EventHandler(this.btnTumunuSil_Click);
            // 
            // btnGeriAl
            // 
            this.btnGeriAl.Location = new System.Drawing.Point(290, 220);
            this.btnGeriAl.Name = "btnGeriAl";
            this.btnGeriAl.Size = new System.Drawing.Size(120, 40);
            this.btnGeriAl.TabIndex = 5;
            this.btnGeriAl.Text = "Geri Al";
            this.btnGeriAl.UseVisualStyleBackColor = true;
            this.btnGeriAl.Click += new System.EventHandler(this.btnGeriAl_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.ClientSize = new System.Drawing.Size(440, 300);
            this.Controls.Add(this.btnGeriAl);
            this.Controls.Add(this.btnTumunuSil);
            this.Controls.Add(this.btnYapistir);
            this.Controls.Add(this.btnKopyala);
            this.Controls.Add(this.btnKes);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Metin İşlemleri";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnKes;
        private System.Windows.Forms.Button btnKopyala;
        private System.Windows.Forms.Button btnYapistir;
        private System.Windows.Forms.Button btnTumunuSil;
        private System.Windows.Forms.Button btnGeriAl;
    }
}
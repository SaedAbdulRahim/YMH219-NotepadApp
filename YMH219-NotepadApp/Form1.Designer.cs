namespace YMH219_NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstNotlar = new ListBox();
            label1 = new Label();
            txtBaslik = new TextBox();
            label2 = new Label();
            rtbIcerik = new RichTextBox();
            lblTarihler = new Label();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            SuspendLayout();
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(12, 12);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(128, 364);
            lstNotlar.TabIndex = 0;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(146, 12);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "Başlık:";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(202, 9);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(586, 27);
            txtBaslik.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(146, 61);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 3;
            label2.Text = "İçerik:";
            // 
            // rtbIcerik
            // 
            rtbIcerik.Location = new Point(202, 61);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(586, 319);
            rtbIcerik.TabIndex = 4;
            rtbIcerik.Text = "";
            // 
            // lblTarihler
            // 
            lblTarihler.AutoSize = true;
            lblTarihler.Location = new Point(202, 383);
            lblTarihler.Name = "lblTarihler";
            lblTarihler.Size = new Size(53, 20);
            lblTarihler.TabIndex = 5;
            lblTarihler.Text = "Tarih: -";
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(12, 409);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(94, 29);
            btnYeni.TabIndex = 6;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(112, 409);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(212, 409);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 8;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(644, 409);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(144, 29);
            btnDisaAktar.TabIndex = 9;
            btnDisaAktar.Text = ".txt Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(lblTarihler);
            Controls.Add(rtbIcerik);
            Controls.Add(label2);
            Controls.Add(txtBaslik);
            Controls.Add(label1);
            Controls.Add(lstNotlar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Not Defteri";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstNotlar;
        private Label label1;
        private TextBox txtBaslik;
        private Label label2;
        private RichTextBox rtbIcerik;
        private Label lblTarihler;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnDisaAktar;
    }
}

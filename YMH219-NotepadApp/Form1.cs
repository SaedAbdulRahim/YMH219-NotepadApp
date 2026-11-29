using System.IO;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();
        private Not? seciliNot = null;
        private readonly string dosyaYolu = Path.Combine(Application.StartupPath, "notlar.json");

        private void DosyayaKaydet()
        {
            try
            {
                string json = JsonSerializer.Serialize(notlar);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosyaya kaydetme sırasında bir hata oluştu: {ex.Message}");
            }
        }

        private void DosyadanYukle()
        {
            if (!File.Exists(dosyaYolu)) return;
            try
            { 
                string json = File.ReadAllText(dosyaYolu);
                notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();

                ListeliGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosyadan yükleme sırasında bir hata oluştu: {ex.Message}");
            }
        }
        private void ListeliGuncelle()
        {
            lstNotlar.Items.Clear();
            foreach (var n in notlar)
            {
                lstNotlar.Items.Add(n);
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DosyadanYukle();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarihler.Text = "Tarih: -";
            seciliNot = null;
            lstNotlar.ClearSelected();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen başlık giriniz."); return;
            }

            if (seciliNot == null)
            {
                seciliNot = new Not
                {
                    Baslik = txtBaslik.Text.Trim(),
                    Icerik = rtbIcerik.Text
                };

                notlar.Add(seciliNot);
            }
            else
            {
                seciliNot.Baslik = txtBaslik.Text.Trim();
                seciliNot.Icerik = rtbIcerik.Text;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
            }

            ListeliGuncelle();
            DosyayaKaydet();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarihler.Text = "Tarih: -";
            seciliNot = null;
            lstNotlar.ClearSelected();


        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Lütfen Silinecek notu seçiniz."); return;
            }
            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                notlar.Remove(seciliNot);
                ListeliGuncelle();
                DosyayaKaydet();
                txtBaslik.Clear();
                rtbIcerik.Clear();
                lblTarihler.Text = "Tarih: -";
                seciliNot = null;
                lstNotlar.ClearSelected();
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Lütfen dışa aktarılacak notu seçiniz.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"{seciliNot.Baslik}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string icerik = $"Başlık: {seciliNot.Baslik}{Environment.NewLine}" +
                                        $"Oluşturma Tarihi: {seciliNot.OlusturmaTarihi}{Environment.NewLine}" +
                                        $"Düzenleme Tarihi: {seciliNot.DuzenlemeTarihi}{Environment.NewLine}{Environment.NewLine}" +
                                        seciliNot.Icerik;
                        File.WriteAllText(sfd.FileName, icerik);
                        MessageBox.Show("Not başarıyla dışa aktarıldı.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Not dışa aktarılırken bir hata oluştu: {ex.Message}");
                    }
                }
            }
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secilen)
            {
                seciliNot = secilen;
                txtBaslik.Text = secilen.Baslik;
                rtbIcerik.Text = secilen.Icerik;
                lblTarihler.Text = $"Tarih: {secilen.OlusturmaTarihi} | Düzenleme: {secilen.DuzenlemeTarihi}";
            }
        }
    }
}

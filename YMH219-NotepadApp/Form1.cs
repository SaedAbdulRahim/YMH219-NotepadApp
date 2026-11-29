namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();

        private Not? seciliNot = null;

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
                txtBaslik.Clear();
                rtbIcerik.Clear();
                lblTarihler.Text = "Tarih: -";
                seciliNot = null;
                lstNotlar.ClearSelected();
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {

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

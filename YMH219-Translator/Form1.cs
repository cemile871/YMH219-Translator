using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();

        private ComboBox cmbKaynak = new ComboBox();
        private ComboBox cmbHedef = new ComboBox();

        private TextBox txtMetin = new TextBox();
        private TextBox txtSonuc = new TextBox();

        private Button btnCevir = new Button();
        private Button btnTemizle = new Button();
        private Button btnKopyala = new Button();
        private Button btnDegistir = new Button();
        private Button btnKaydet = new Button();

        private Label lblDurum = new Label();
        private ListBox lstGecmis = new ListBox();

        private readonly Dictionary<string, string> diller = new()
        {
            { "Türkçe", "tr" },
            { "İngilizce", "en" },
            { "Almanca", "de" },
            { "Fransızca", "fr" },
            { "İspanyolca", "es" },
            { "İtalyanca", "it" },
            { "Arapça", "ar" },
            { "Rusça", "ru" },
            { "Japonca", "ja" },
            { "Korece", "ko" }
        };

        public Form1()
        {
            InitializeComponent();
            ArayuzOlustur();
        }

        private void ArayuzOlustur()
        {
            Controls.Clear();

            Text = "Çok Dilli Sözlük ve Çeviri";
            ClientSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BackColor = Color.FromArgb(240, 244, 248);
            Font = new Font("Segoe UI", 10);

            Label baslik = new Label
            {
                Text = "ÇOK DİLLİ ÇEVİRİ UYGULAMASI",
                Location = new Point(0, 0),
                Size = new Size(900, 70),
                BackColor = Color.FromArgb(25, 45, 75),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(baslik);

            EtiketEkle("Kaynak Dil", 30, 85);
            EtiketEkle("Hedef Dil", 470, 85);

            cmbKaynak.SetBounds(30, 115, 330, 35);
            cmbHedef.SetBounds(470, 115, 400, 35);

            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (string dil in diller.Keys)
            {
                cmbKaynak.Items.Add(dil);
                cmbHedef.Items.Add(dil);
            }

            cmbKaynak.SelectedItem = "Türkçe";
            cmbHedef.SelectedItem = "İngilizce";

            Controls.Add(cmbKaynak);
            Controls.Add(cmbHedef);

            ButonHazirla(btnDegistir, "⇄", 375, 110, 80,
                Color.FromArgb(75, 85, 110));

            EtiketEkle("Çevrilecek Metin", 30, 165);
            EtiketEkle("Çeviri Sonucu", 470, 165);

            txtMetin.SetBounds(30, 195, 400, 160);
            txtSonuc.SetBounds(470, 195, 400, 160);

            txtMetin.Multiline = true;
            txtSonuc.Multiline = true;

            txtMetin.ScrollBars = ScrollBars.Vertical;
            txtSonuc.ScrollBars = ScrollBars.Vertical;

            txtSonuc.ReadOnly = true;
            txtSonuc.BackColor = Color.White;

            txtMetin.Font = new Font("Segoe UI", 12);
            txtSonuc.Font = new Font("Segoe UI", 12);

            Controls.Add(txtMetin);
            Controls.Add(txtSonuc);

            ButonHazirla(btnCevir, "Çevir", 30, 370, 260,
                Color.FromArgb(35, 95, 180));

            ButonHazirla(btnTemizle, "Temizle", 310, 370, 260,
                Color.FromArgb(100, 110, 125));

            ButonHazirla(btnKopyala, "Sonucu Kopyala", 590, 370, 280,
                Color.FromArgb(25, 135, 85));

            lblDurum.SetBounds(30, 420, 840, 35);
            lblDurum.Text = "Çeviri yapmak için metin giriniz.";
            lblDurum.ForeColor = Color.DarkSlateGray;

            Controls.Add(lblDurum);

            EtiketEkle("Çeviri Geçmişi", 30, 465);

            lstGecmis.SetBounds(30, 495, 840, 95);
            lstGecmis.HorizontalScrollbar = true;

            Controls.Add(lstGecmis);

            ButonHazirla(btnKaydet, "Geçmişi Dosyaya Kaydet",
                30, 600, 300, Color.FromArgb(25, 45, 75));

            btnCevir.Click += BtnCevir_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKopyala.Click += BtnKopyala_Click;
            btnDegistir.Click += BtnDegistir_Click;
            btnKaydet.Click += BtnKaydet_Click;
        }

        private void EtiketEkle(string metin, int x, int y)
        {
            Label etiket = new Label
            {
                Text = metin,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 45, 75)
            };

            Controls.Add(etiket);
        }

        private void ButonHazirla(Button buton, string metin,
            int x, int y, int genislik, Color renk)
        {
            buton.Text = metin;
            buton.SetBounds(x, y, genislik, 40);
            buton.BackColor = renk;
            buton.ForeColor = Color.White;
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.Cursor = Cursors.Hand;

            buton.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            Controls.Add(buton);
        }

        private async void BtnCevir_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMetin.Text))
            {
                DurumGoster("Lütfen çevrilecek metni giriniz.", Color.Firebrick);
                return;
            }

            if (cmbKaynak.SelectedIndex == cmbHedef.SelectedIndex)
            {
                DurumGoster("Kaynak ve hedef dil farklı olmalıdır.", Color.Firebrick);
                return;
            }

            btnCevir.Enabled = false;
            btnTemizle.Enabled = false;
            btnDegistir.Enabled = false;

            cmbKaynak.Enabled = false;
            cmbHedef.Enabled = false;
            txtMetin.ReadOnly = true;

            txtSonuc.Clear();

            DurumGoster("Çeviri yapılıyor...", Color.DarkOrange);

            try
            {
                string kaynak = cmbKaynak.SelectedItem!.ToString()!;
                string hedef = cmbHedef.SelectedItem!.ToString()!;
                string metin = txtMetin.Text.Trim();

                string sonuc = await servis.CevirAsync(
                    metin, diller[kaynak], diller[hedef]);

                txtSonuc.Text = sonuc;

                lstGecmis.Items.Insert(0,
                    $"{kaynak} → {hedef} | {metin} → {sonuc}");

                DurumGoster("Çeviri başarıyla tamamlandı.", Color.ForestGreen);
            }
            catch (HttpRequestException)
            {
                DurumGoster(
                    "Bağlantı hatası! İnternet bağlantınızı kontrol ediniz.",
                    Color.Firebrick);
            }
            catch (TaskCanceledException)
            {
                DurumGoster("İstek zaman aşımına uğradı.", Color.Firebrick);
            }
            catch (ArgumentException ex)
            {
                DurumGoster(ex.Message, Color.Firebrick);
            }
            catch (InvalidOperationException ex)
            {
                DurumGoster(ex.Message, Color.Firebrick);
            }
            catch (Exception)
            {
                DurumGoster(
                    "Beklenmeyen bir servis hatası oluştu.",
                    Color.Firebrick);
            }
            finally
            {
                btnCevir.Enabled = true;
                btnTemizle.Enabled = true;
                btnDegistir.Enabled = true;

                cmbKaynak.Enabled = true;
                cmbHedef.Enabled = true;
                txtMetin.ReadOnly = false;
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            txtMetin.Clear();
            txtSonuc.Clear();

            DurumGoster("Metin alanları temizlendi.", Color.DarkSlateGray);

            txtMetin.Focus();
        }

        private void BtnKopyala_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                DurumGoster("Kopyalanacak çeviri bulunamadı.", Color.Firebrick);
                return;
            }

            try
            {
                Clipboard.SetText(txtSonuc.Text);

                DurumGoster("Çeviri panoya kopyalandı.", Color.ForestGreen);
            }
            catch (Exception)
            {
                DurumGoster("Kopyalama işlemi başarısız.", Color.Firebrick);
            }
        }

        private void BtnDegistir_Click(object? sender, EventArgs e)
        {
            int gecici = cmbKaynak.SelectedIndex;

            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = gecici;

            if (!string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                string eskiMetin = txtMetin.Text;
                txtMetin.Text = txtSonuc.Text;
                txtSonuc.Text = eskiMetin;
            }

            DurumGoster("Diller değiştirildi.", Color.DarkSlateGray);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (lstGecmis.Items.Count == 0)
            {
                DurumGoster("Henüz çeviri geçmişi yok.", Color.Firebrick);
                return;
            }

            using SaveFileDialog pencere = new SaveFileDialog();

            pencere.Filter = "Metin Dosyası (*.txt)|*.txt";
            pencere.FileName = "CeviriGecmisi.txt";

            if (pencere.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<string> kayitlar = new List<string>();

                    foreach (object kayit in lstGecmis.Items)
                    {
                        kayitlar.Add(kayit.ToString() ?? "");
                    }

                    File.WriteAllLines(pencere.FileName, kayitlar);

                    DurumGoster("Çeviri geçmişi kaydedildi.", Color.ForestGreen);
                }
                catch (Exception)
                {
                    DurumGoster("Dosya kaydedilemedi.", Color.Firebrick);
                }
            }
        }

        private void DurumGoster(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = renk;
        }
    }
}
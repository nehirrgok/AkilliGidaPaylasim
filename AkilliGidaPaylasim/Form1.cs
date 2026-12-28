
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AkilliGidaPaylasim.Core.Models;
using AkilliGidaPaylasim.Core.Interfaces;

namespace AkilliGidaPaylasim
{
    public partial class Form1 : Form
    {
        private Panel pnlMenu;
        private Panel pnlIcerik;

        private List<Gida> gidalar = new List<Gida>();
        private List<Bagis> bagislar = new List<Bagis>();
        private List<Kullanici> kullanicilar = new List<Kullanici>();

        private Bagisci aktifBagisci;
        private Gonullu aktifGonullu;

        private int sonrakiGidaId = 1;
        private int sonrakiBagisId = 1;

        private Color koyuYesil = Color.FromArgb(30, 75, 55);
        private Color yesil = Color.FromArgb(55, 125, 90);
        private Color arkaPlan = Color.FromArgb(245, 248, 244);

        public Form1()
        {
            InitializeComponent();

            aktifBagisci = new Bagisci(
                1, "Örnek Bağışçı", "bagisci@ornek.com", "05550000000");

            aktifGonullu = new Gonullu(
                2, "Örnek Gönüllü", "gonullu@ornek.com", "05551111111");

            kullanicilar.Add(aktifBagisci);
            kullanicilar.Add(aktifGonullu);

            TasarimiOlustur();
            AnaSayfaGoster();
        }

        private void TasarimiOlustur()
        {
            this.Text = "Akıllı Gıda Paylaşım Ağı";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = arkaPlan;

            pnlMenu = new Panel();
            pnlMenu.Size = new Size(220, 700);
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.BackColor = koyuYesil;
            this.Controls.Add(pnlMenu);

            Label lblLogo = new Label();
            lblLogo.Text = "GIDA PAYLAŞIM";
            lblLogo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Size = new Size(210, 65);
            lblLogo.Location = new Point(5, 25);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            pnlMenu.Controls.Add(lblLogo);
            Label lblHazirlayan = new Label();
            lblHazirlayan.Text = "Hazırlayan:\nNehir Gök";
            lblHazirlayan.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblHazirlayan.ForeColor = Color.White;
            lblHazirlayan.Size = new Size(210, 50);
            lblHazirlayan.Location = new Point(5, 620);
            lblHazirlayan.TextAlign = ContentAlignment.MiddleCenter;
            pnlMenu.Controls.Add(lblHazirlayan);

            string[] butonIsimleri =
            {
                "Ana Sayfa",
                "Gıdaları Listele",
                "Gıda Bağışı Yap",
                "Bağışlarım",
                "Teslimatlar",
                "Raporlar"
            };

            string[] butonAdlari =
            {
                "btnAnaSayfa",
                "btnGidaListele",
                "btnGidaEkle",
                "btnBagislar",
                "btnTeslimatlar",
                "btnRaporlar"
            };

            for (int i = 0; i < butonIsimleri.Length; i++)
            {
                Button btn = new Button();

                btn.Name = butonAdlari[i];
                btn.Text = butonIsimleri[i];
                btn.Size = new Size(200, 45);
                btn.Location = new Point(10, 110 + (i * 60));
                btn.BackColor = yesil;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;

                string sayfa = butonIsimleri[i];

                btn.Click += (sender, e) => SayfaAc(sayfa);

                pnlMenu.Controls.Add(btn);
            }

            pnlIcerik = new Panel();
            pnlIcerik.Location = new Point(220, 0);
            pnlIcerik.Size = new Size(865, 660);
            pnlIcerik.BackColor = arkaPlan;
            pnlIcerik.AutoScroll = true;

            this.Controls.Add(pnlIcerik);
        }

        private void SayfaAc(string sayfa)
        {
            if (sayfa == "Ana Sayfa")
                AnaSayfaGoster();

            else if (sayfa == "Gıdaları Listele")
                GidalariListele();

            else if (sayfa == "Gıda Bağışı Yap")
                GidaEkleSayfasi();

            else if (sayfa == "Bağışlarım")
                BagislariGoster();

            else if (sayfa == "Teslimatlar")
                TeslimatlariGoster();

            else if (sayfa == "Raporlar")
                RaporlariGoster();
        }

        private void SayfayiTemizle()
        {
            pnlIcerik.Controls.Clear();
        }

        private Label BaslikOlustur(string metin)
        {
            Label lbl = new Label();

            lbl.Text = metin;
            lbl.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            lbl.ForeColor = koyuYesil;
            lbl.Location = new Point(35, 25);
            lbl.Size = new Size(750, 50);

            return lbl;
        }

        private Button ButonOlustur(string metin, int x, int y, int genislik)
        {
            Button btn = new Button();

            btn.Text = metin;
            btn.Location = new Point(x, y);
            btn.Size = new Size(genislik, 42);
            btn.BackColor = yesil;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

        private Label BilgiEtiketi(string metin, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = metin;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(200, 28);
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = koyuYesil;

            return lbl;
        }

        // ANA SAYFA

        private void AnaSayfaGoster()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Hoş Geldiniz!"));

            Label aciklama = new Label();
            aciklama.Text = "Akıllı Gıda Paylaşım Ağı yönetim paneli";
            aciklama.Location = new Point(38, 85);
            aciklama.Size = new Size(500, 30);
            aciklama.Font = new Font("Segoe UI", 11);
            aciklama.ForeColor = Color.Gray;
            pnlIcerik.Controls.Add(aciklama);

            string[] kartBasliklari =
            {
                "Toplam Gıda",
                "Bekleyen Bağış",
                "Tamamlanan Teslimat"
            };

            string[] kartSayilari =
            {
                gidalar.Count.ToString(),
                BekleyenBagisSayisi().ToString(),
                TamamlananTeslimatSayisi().ToString()
            };

            Color[] renkler =
            {
                yesil,
                Color.FromArgb(220, 160, 65),
                Color.FromArgb(65, 125, 155)
            };

            for (int i = 0; i < 3; i++)
            {
                Panel kart = new Panel();
                kart.Size = new Size(245, 140);
                kart.Location = new Point(35 + (i * 265), 155);
                kart.BackColor = Color.White;
                kart.BorderStyle = BorderStyle.FixedSingle;

                Label kartBaslik = new Label();
                kartBaslik.Text = kartBasliklari[i];
                kartBaslik.Location = new Point(15, 20);
                kartBaslik.Size = new Size(220, 30);
                kartBaslik.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                kartBaslik.ForeColor = Color.Gray;

                Label sayi = new Label();
                sayi.Text = kartSayilari[i];
                sayi.Location = new Point(15, 60);
                sayi.Size = new Size(220, 55);
                sayi.Font = new Font("Segoe UI", 26, FontStyle.Bold);
                sayi.ForeColor = renkler[i];

                kart.Controls.Add(kartBaslik);
                kart.Controls.Add(sayi);

                pnlIcerik.Controls.Add(kart);
            }

            Label sonGidaBaslik = new Label();
            sonGidaBaslik.Text = "Son Eklenen Gıdalar";
            sonGidaBaslik.Location = new Point(35, 335);
            sonGidaBaslik.Size = new Size(400, 40);
            sonGidaBaslik.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            sonGidaBaslik.ForeColor = koyuYesil;
            pnlIcerik.Controls.Add(sonGidaBaslik);

            DataGridView tablo = TabloOlustur(35, 385, 780, 190);

            tablo.Columns.Add("Ad", "Gıda Adı");
            tablo.Columns.Add("Kategori", "Kategori");
            tablo.Columns.Add("Miktar", "Miktar");
            tablo.Columns.Add("Durum", "Durum");

            for (int i = gidalar.Count - 1; i >= 0 && i >= gidalar.Count - 5; i--)
            {
                Gida gida = gidalar[i];

                tablo.Rows.Add(
                    gida.GidaAdi,
                    gida.Kategori,
                    gida.Miktar + " " + gida.Birim,
                    gida.Durum);
            }

            pnlIcerik.Controls.Add(tablo);
        }

        // GIDALARI LISTELE

        private void GidalariListele()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Gıdaları Listele"));

            Button ekle = ButonOlustur("Yeni Gıda Ekle", 620, 35, 180);
            ekle.Click += (s, e) => GidaEkleSayfasi();
            pnlIcerik.Controls.Add(ekle);

            DataGridView tablo = TabloOlustur(35, 110, 780, 430);

            tablo.Columns.Add("Id", "Gıda No");
            tablo.Columns.Add("Ad", "Gıda Adı");
            tablo.Columns.Add("Kategori", "Kategori");
            tablo.Columns.Add("Miktar", "Miktar");
            tablo.Columns.Add("Tarih", "Son Tüketim");
            tablo.Columns.Add("Durum", "Durum");

            foreach (Gida gida in gidalar)
            {
                tablo.Rows.Add(
                    gida.GidaId,
                    gida.GidaAdi,
                    gida.Kategori,
                    gida.Miktar + " " + gida.Birim,
                    gida.SonTuketimTarihi,
                    gida.Durum);
            }

            pnlIcerik.Controls.Add(tablo);

            if (gidalar.Count == 0)
                BosListeMesaji("Henüz sisteme gıda eklenmedi.");
        }

        // YENI GIDA EKLEME

        private void GidaEkleSayfasi()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Gıda Bağışı Yap"));

            TextBox txtAd = new TextBox();
            txtAd.Location = new Point(250, 120);
            txtAd.Size = new Size(300, 30);

            ComboBox cmbKategori = new ComboBox();
            cmbKategori.Location = new Point(250, 180);
            cmbKategori.Size = new Size(300, 30);
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Items.AddRange(new object[]
            {
                "Sebze",
                "Meyve",
                "Bakliyat",
                "Süt Ürünleri",
                "Et Ürünleri",
                "Unlu Mamuller",
                "Diğer"
            });
            cmbKategori.SelectedIndex = 0;

            NumericUpDown numMiktar = new NumericUpDown();
            numMiktar.Location = new Point(250, 240);
            numMiktar.Size = new Size(300, 30);
            numMiktar.Minimum = 1;
            numMiktar.Maximum = 10000;
            numMiktar.Value = 1;

            ComboBox cmbBirim = new ComboBox();
            cmbBirim.Location = new Point(250, 300);
            cmbBirim.Size = new Size(300, 30);
            cmbBirim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBirim.Items.AddRange(new object[]
            {
                "Adet", "Kg", "Litre", "Paket"
            });
            cmbBirim.SelectedIndex = 0;

            DateTimePicker tarih = new DateTimePicker();
            tarih.Location = new Point(250, 360);
            tarih.Size = new Size(300, 30);
            tarih.Format = DateTimePickerFormat.Short;

            TextBox txtAciklama = new TextBox();
            txtAciklama.Location = new Point(250, 420);
            txtAciklama.Size = new Size(300, 70);
            txtAciklama.Multiline = true;

            pnlIcerik.Controls.Add(BilgiEtiketi("Gıda Adı", 250, 95));
            pnlIcerik.Controls.Add(txtAd);

            pnlIcerik.Controls.Add(BilgiEtiketi("Kategori", 250, 155));
            pnlIcerik.Controls.Add(cmbKategori);

            pnlIcerik.Controls.Add(BilgiEtiketi("Miktar", 250, 215));
            pnlIcerik.Controls.Add(numMiktar);

            pnlIcerik.Controls.Add(BilgiEtiketi("Birim", 250, 275));
            pnlIcerik.Controls.Add(cmbBirim);

            pnlIcerik.Controls.Add(BilgiEtiketi("Son Tüketim Tarihi", 250, 335));
            pnlIcerik.Controls.Add(tarih);

            pnlIcerik.Controls.Add(BilgiEtiketi("Açıklama", 250, 395));
            pnlIcerik.Controls.Add(txtAciklama);

            Button kaydet = ButonOlustur("Gıdayı Kaydet", 250, 520, 300);

            kaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    MessageBox.Show("Lütfen gıda adını girin.");
                    return;
                }

                Gida yeniGida = new Gida(
                    sonrakiGidaId,
                    txtAd.Text,
                    cmbKategori.Text,
                    (int)numMiktar.Value,
                    cmbBirim.Text,
                    tarih.Value.ToShortDateString(),
                    txtAciklama.Text
                );

                gidalar.Add(yeniGida);
                sonrakiGidaId++;

                MessageBox.Show("Gıda başarıyla eklendi!");

                GidalariListele();
            };

            pnlIcerik.Controls.Add(kaydet);
        }

        // BAGISLARIM

        private void BagislariGoster()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Bağışlarım"));

            DataGridView tablo = TabloOlustur(35, 110, 780, 400);

            tablo.Columns.Add("Id", "Bağış No");
            tablo.Columns.Add("Gida", "Gıda Adı");
            tablo.Columns.Add("Miktar", "Miktar");
            tablo.Columns.Add("Tarih", "Bağış Tarihi");
            tablo.Columns.Add("Durum", "Durum");

            foreach (Bagis bagis in bagislar)
            {
                tablo.Rows.Add(
                    bagis.BagisId,
                    bagis.Gida.GidaAdi,
                    bagis.Miktar + " " + bagis.Gida.Birim,
                    bagis.BagisTarihi,
                    bagis.Durum);
            }

            pnlIcerik.Controls.Add(tablo);

            Button bagisYap = ButonOlustur("Yeni Bağış Oluştur", 35, 535, 220);
            bagisYap.Click += (s, e) => BagisOlusturSayfasi();
            pnlIcerik.Controls.Add(bagisYap);

            if (bagislar.Count == 0)
                BosListeMesaji("Henüz bağış kaydı bulunmuyor.");
        }

        private void BagisOlusturSayfasi()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Yeni Bağış Oluştur"));

            ComboBox cmbGida = new ComboBox();
            cmbGida.Location = new Point(250, 160);
            cmbGida.Size = new Size(300, 30);
            cmbGida.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGida.DisplayMember = "GidaAdi";

            foreach (Gida gida in gidalar)
                cmbGida.Items.Add(gida);

            NumericUpDown miktar = new NumericUpDown();
            miktar.Location = new Point(250, 240);
            miktar.Size = new Size(300, 30);
            miktar.Minimum = 1;
            miktar.Maximum = 10000;
            miktar.Value = 1;

            pnlIcerik.Controls.Add(BilgiEtiketi("Bağışlanacak Gıda", 250, 130));
            pnlIcerik.Controls.Add(cmbGida);

            pnlIcerik.Controls.Add(BilgiEtiketi("Bağış Miktarı", 250, 210));
            pnlIcerik.Controls.Add(miktar);

            Button kaydet = ButonOlustur("Bağışı Oluştur", 250, 310, 300);

            kaydet.Click += (s, e) =>
            {
                if (cmbGida.SelectedItem == null)
                {
                    MessageBox.Show("Önce bir gıda seçmelisiniz.");
                    return;
                }

                Gida secilenGida = (Gida)cmbGida.SelectedItem;

                if ((int)miktar.Value > secilenGida.Miktar)
                {
                    MessageBox.Show("Bağış miktarı mevcut gıda miktarından fazla olamaz.");
                    return;
                }

                Bagis yeniBagis = new Bagis(
                    sonrakiBagisId,
                    aktifBagisci,
                    secilenGida,
                    (int)miktar.Value,
                    DateTime.Now.ToShortDateString()
                );

                bagislar.Add(yeniBagis);
                sonrakiBagisId++;

                MessageBox.Show("Bağış başarıyla oluşturuldu!");

                BagislariGoster();
            };

            pnlIcerik.Controls.Add(kaydet);

            if (gidalar.Count == 0)
                BosListeMesaji("Bağış oluşturmak için önce gıda eklemelisiniz.");
        }

        // TESLIMATLAR

        private void TeslimatlariGoster()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Teslimatlar"));

            DataGridView tablo = TabloOlustur(35, 110, 780, 390);

            tablo.Columns.Add("Id", "Bağış No");
            tablo.Columns.Add("Gida", "Gıda");
            tablo.Columns.Add("Miktar", "Miktar");
            tablo.Columns.Add("Durum", "Teslimat Durumu");

            foreach (Bagis bagis in bagislar)
            {
                tablo.Rows.Add(
                    bagis.BagisId,
                    bagis.Gida.GidaAdi,
                    bagis.Miktar + " " + bagis.Gida.Birim,
                    bagis.Durum);
            }

            pnlIcerik.Controls.Add(tablo);

            Button tamamla = ButonOlustur("Seçili Teslimatı Tamamla", 35, 520, 260);

            tamamla.Click += (s, e) =>
            {
                if (tablo.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen bir bağış seçin.");
                    return;
                }

                int id = Convert.ToInt32(
                    tablo.SelectedRows[0].Cells[0].Value);

                foreach (Bagis bagis in bagislar)
                {
                    if (bagis.BagisId == id)
                    {
                        bagis.Durum = "Tamamlandı";
                        break;
                    }
                }

                MessageBox.Show("Teslimat tamamlandı!");
                TeslimatlariGoster();
            };

            pnlIcerik.Controls.Add(tamamla);

            if (bagislar.Count == 0)
                BosListeMesaji("Henüz teslimat kaydı bulunmuyor.");
        }

        // RAPORLAR

        private void RaporlariGoster()
        {
            SayfayiTemizle();

            pnlIcerik.Controls.Add(BaslikOlustur("Sistem Raporları"));

            string[] raporlar =
            {
                "Toplam Gıda Sayısı: " + gidalar.Count,
                "Toplam Bağış Sayısı: " + bagislar.Count,
                "Bekleyen Bağış Sayısı: " + BekleyenBagisSayisi(),
                "Tamamlanan Teslimat Sayısı: " + TamamlananTeslimatSayisi(),
                "Sistemdeki Kullanıcı Sayısı: " + kullanicilar.Count
            };

            for (int i = 0; i < raporlar.Length; i++)
            {
                Panel kart = new Panel();
                kart.Location = new Point(60, 120 + (i * 75));
                kart.Size = new Size(700, 55);
                kart.BackColor = Color.White;
                kart.BorderStyle = BorderStyle.FixedSingle;

                Label lbl = new Label();
                lbl.Text = raporlar[i];
                lbl.Location = new Point(20, 10);
                lbl.Size = new Size(650, 35);
                lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                lbl.ForeColor = koyuYesil;

                kart.Controls.Add(lbl);
                pnlIcerik.Controls.Add(kart);
            }

            // Polimorfizm: Alt sınıflar, Kullanici referansı üzerinden çağrılır.
            Label kullaniciBaslik = new Label();
            kullaniciBaslik.Text = "Sistemdeki Kullanıcılar";
            kullaniciBaslik.Location = new Point(60, 520);
            kullaniciBaslik.Size = new Size(400, 35);
            kullaniciBaslik.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            pnlIcerik.Controls.Add(kullaniciBaslik);

            Label kullaniciBilgi = new Label();
            kullaniciBilgi.Location = new Point(60, 560);
            kullaniciBilgi.Size = new Size(700, 50);
            kullaniciBilgi.Font = new Font("Segoe UI", 10);

            string metin = "";

            foreach (Kullanici kullanici in kullanicilar)
            {
                metin += kullanici.RolBilgisi() + ": " +
                         kullanici.KullaniciBilgisi() + Environment.NewLine;
            }

            kullaniciBilgi.Text = metin;
            pnlIcerik.Controls.Add(kullaniciBilgi);
        }

        // ORTAK YARDIMCI METOTLAR

        private DataGridView TabloOlustur(int x, int y, int genislik, int yukseklik)
        {
            DataGridView tablo = new DataGridView();

            tablo.Location = new Point(x, y);
            tablo.Size = new Size(genislik, yukseklik);
            tablo.BackgroundColor = Color.White;
            tablo.BorderStyle = BorderStyle.None;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.ReadOnly = true;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablo.RowHeadersVisible = false;
            tablo.Font = new Font("Segoe UI", 9);

            tablo.ColumnHeadersDefaultCellStyle.BackColor = koyuYesil;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            tablo.EnableHeadersVisualStyles = false;

            return tablo;
        }

        private void BosListeMesaji(string mesaj)
        {
            Label lbl = new Label();

            lbl.Text = mesaj;
            lbl.Location = new Point(35, 570);
            lbl.Size = new Size(750, 35);
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lbl.ForeColor = Color.Gray;

            pnlIcerik.Controls.Add(lbl);
        }

        private int BekleyenBagisSayisi()
        {
            int sayi = 0;

            foreach (Bagis bagis in bagislar)
            {
                if (bagis.Durum == "Beklemede")
                    sayi++;
            }

            return sayi;
        }

        private int TamamlananTeslimatSayisi()
        {
            int sayi = 0;

            foreach (Bagis bagis in bagislar)
            {
                if (bagis.Durum == "Tamamlandı")
                    sayi++;
            }

            return sayi;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

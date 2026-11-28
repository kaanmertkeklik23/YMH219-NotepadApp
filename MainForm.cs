using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp
{
    public class MainForm : Form
    {
        private readonly NotDeposu _depo;
        private EliteVirtualList<NotItem> _lstNotlar;
        private EliteTextField _txtArama;
        private EliteSelect _cmbFiltreKategori;
        private EliteTextField _txtBaslik;
        private EliteSelect _cmbKategori;
        private RichTextBox _rtbIcerik;
        private Label _lblTarihBilgi;
        private Label _lblDurum;
        private EliteStatCard _statToplam;
        private EliteStatCard _statFiltre;
        private EliteStatCard _statFormat;
        private List<NotItem> _filtrelenmisNotlar = new List<NotItem>();

        public MainForm()
        {
            string veriYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json");
            _depo = new NotDeposu(veriYolu);

            AutoScaleMode = AutoScaleMode.None;
            InitializeComponents();
            YukleVeListele();
        }

        private void InitializeComponents()
        {
            Text = "YMH219 — NoteStudio Pro | JSON Serileştirme & Dosya Yönetimi";
            ClientSize = new Size(1060, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = EliteTheme.BgCanvas;
            ForeColor = EliteTheme.TextPrimary;
            Font = EliteTheme.Font(13f);

            var header = new EliteHeaderBar
            {
                Title = "NOTESTUDIO PRO  —  JSON Serileştirme & Dosya İşlemleri",
                Subtitle = "System.Text.Json  •  StreamReader / StreamWriter  •  Otomatik Kayıt & Düz Metin (.TXT) Dışa Aktarım",
                BadgeText = "● AUTO-SAVE ACTIVE",
                AccentColor = EliteTheme.AccentBlue
            };

            // Üst KPI İstatistik Kartları
            _statToplam = new EliteStatCard
            {
                Location = new Point(20, 84),
                Size = new Size(328, 72),
                Title = "TOPLAM KAYITLI NOT",
                Value = "0 Not",
                Subtitle = "● notlar.json ile senkronize",
                AccentColor = EliteTheme.AccentBlue
            };

            _statFiltre = new EliteStatCard
            {
                Location = new Point(364, 84),
                Size = new Size(332, 72),
                Title = "AKTİF LİSTE / FİLTRE",
                Value = "0 Gösterilen",
                Subtitle = "Kategori: Tümü",
                AccentColor = EliteTheme.AccentEmerald
            };

            _statFormat = new EliteStatCard
            {
                Location = new Point(712, 84),
                Size = new Size(328, 72),
                Title = "DEPOLAMA & SERİLEŞTİRME",
                Value = "JSON + TXT",
                Subtitle = "Otomatik Kayıt (Auto-Save) Aktif",
                AccentColor = EliteTheme.AccentIndigo
            };

            // Sol Kart: Arama, Kategori Filtresi ve Özel Çizimli Not Listesi
            EliteCardPanel pnlSol = new EliteCardPanel
            {
                Location = new Point(20, 170),
                Size = new Size(356, 464),
                AccentStripeColor = EliteTheme.AccentBlue,
                SectionTitle = "ARAMA VE KATEGORİ FİLTRESİ"
            };

            _txtArama = new EliteTextField("Başlık veya içerikte ara...")
            {
                Location = new Point(16, 38),
                Size = new Size(202, 34)
            };
            _txtArama.TextChangedValue += (s, e) => ListeyiGuncelle();

            _cmbFiltreKategori = new EliteSelect
            {
                Location = new Point(226, 38),
                Size = new Size(114, 34)
            };
            _cmbFiltreKategori.SetItems("Tümü", "Genel", "Ders", "Ödev", "Kişisel");
            _cmbFiltreKategori.SelectedIndexChanged += (s, e) => ListeyiGuncelle();

            Label lblListe = new Label
            {
                Text = "NOT KOLEKSİYONU (List<NotItem>)",
                Location = new Point(16, 80),
                Size = new Size(320, 18),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(11f)
            };

            _lstNotlar = new EliteVirtualList<NotItem>
            {
                Location = new Point(16, 102),
                Size = new Size(324, 298),
                ItemHeight = 56,
                ItemRenderer = RenderNotRow
            };
            _lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            EliteButton btnYeniTemizle = new EliteButton
            {
                Text = "+ Yeni Not",
                Location = new Point(16, 412),
                Size = new Size(156, 36),
                ColorTop = Color.FromArgb(71, 85, 105),
                ColorBottom = Color.FromArgb(51, 65, 85)
            };
            btnYeniTemizle.Click += (s, e) => FormuTemizle();

            EliteButton btnTxtAktar = new EliteButton
            {
                Text = ".TXT Dışa Aktar",
                Location = new Point(184, 412),
                Size = new Size(156, 36),
                ColorTop = EliteTheme.AccentTeal,
                ColorBottom = Color.FromArgb(13, 148, 136)
            };
            btnTxtAktar.Click += (s, e) => TxtDisaAktar();

            pnlSol.Controls.AddRange(new Control[] { _txtArama, _cmbFiltreKategori, lblListe, _lstNotlar, btnYeniTemizle, btnTxtAktar });

            // Sağ Kart: Not Düzenleyici
            EliteCardPanel pnlSag = new EliteCardPanel
            {
                Location = new Point(392, 170),
                Size = new Size(648, 464),
                AccentStripeColor = EliteTheme.AccentIndigo,
                SectionTitle = "NOT BAŞLIĞI VE KATEGORİ SEÇİMİ"
            };

            _txtBaslik = new EliteTextField("Not başlığını giriniz...")
            {
                Location = new Point(18, 38),
                Size = new Size(454, 34)
            };

            _cmbKategori = new EliteSelect
            {
                Location = new Point(484, 38),
                Size = new Size(146, 34)
            };
            _cmbKategori.SetItems("Genel", "Ders", "Ödev", "Kişisel");

            _lblTarihBilgi = new Label
            {
                Text = "Oluşturma: -   •   Son Düzenleme: -",
                Location = new Point(18, 78),
                Size = new Size(610, 18),
                ForeColor = Color.FromArgb(125, 211, 252),
                Font = EliteTheme.Mono(11.5f)
            };

            // Biçimlendirme Çubuğu
            EliteButton btnKalin = new EliteButton
            {
                Text = "B Kalın",
                Location = new Point(18, 102),
                Size = new Size(92, 30),
                ColorTop = Color.FromArgb(51, 65, 85),
                ColorBottom = Color.FromArgb(30, 41, 59)
            };
            btnKalin.Click += (s, e) => YaziStiliDegistir(FontStyle.Bold);

            EliteButton btnItalik = new EliteButton
            {
                Text = "I İtalik",
                Location = new Point(116, 102),
                Size = new Size(92, 30),
                ColorTop = Color.FromArgb(51, 65, 85),
                ColorBottom = Color.FromArgb(30, 41, 59)
            };
            btnItalik.Click += (s, e) => YaziStiliDegistir(FontStyle.Italic);

            EliteButton btnAltiCizili = new EliteButton
            {
                Text = "U Altı Çizili",
                Location = new Point(214, 102),
                Size = new Size(110, 30),
                ColorTop = Color.FromArgb(51, 65, 85),
                ColorBottom = Color.FromArgb(30, 41, 59)
            };
            btnAltiCizili.Click += (s, e) => YaziStiliDegistir(FontStyle.Underline);

            EliteButton btnYukle = new EliteButton
            {
                Text = "JSON Yükle",
                Location = new Point(520, 102),
                Size = new Size(110, 30),
                ColorTop = Color.FromArgb(71, 85, 105),
                ColorBottom = Color.FromArgb(51, 65, 85)
            };
            btnYukle.Click += (s, e) => YukleVeListele();

            Panel pnlEditorBorder = new Panel
            {
                Location = new Point(18, 140),
                Size = new Size(612, 258),
                BackColor = EliteTheme.BgInput
            };
            pnlEditorBorder.Paint += (s, e) =>
            {
                using (Pen p = new Pen(EliteTheme.BorderSubtle, 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlEditorBorder.Width - 1, pnlEditorBorder.Height - 1);
            };

            _rtbIcerik = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(592, 238),
                BackColor = EliteTheme.BgInput,
                ForeColor = EliteTheme.TextPrimary,
                Font = EliteTheme.Font(13.5f),
                BorderStyle = BorderStyle.None
            };
            pnlEditorBorder.Controls.Add(_rtbIcerik);

            EliteButton btnEkle = new EliteButton
            {
                Text = "+ Notu Ekle",
                Location = new Point(18, 412),
                Size = new Size(146, 36),
                ColorTop = EliteTheme.AccentEmerald,
                ColorBottom = Color.FromArgb(5, 150, 105)
            };
            btnEkle.Click += (s, e) => NotEkle();

            EliteButton btnGuncelle = new EliteButton
            {
                Text = "Notu Güncelle",
                Location = new Point(172, 412),
                Size = new Size(152, 36),
                ColorTop = EliteTheme.AccentBlue,
                ColorBottom = Color.FromArgb(37, 99, 235)
            };
            btnGuncelle.Click += (s, e) => NotGuncelle();

            EliteButton btnSil = new EliteButton
            {
                Text = "Notu Sil",
                Location = new Point(332, 412),
                Size = new Size(136, 36),
                ColorTop = EliteTheme.AccentRose,
                ColorBottom = Color.FromArgb(225, 29, 72)
            };
            btnSil.Click += (s, e) => NotSil();

            EliteButton btnKaydet = new EliteButton
            {
                Text = "JSON Kaydet",
                Location = new Point(476, 412),
                Size = new Size(154, 36),
                ColorTop = EliteTheme.AccentIndigo,
                ColorBottom = Color.FromArgb(79, 70, 229)
            };
            btnKaydet.Click += (s, e) => ManuelKaydet();

            pnlSag.Controls.AddRange(new Control[]
            {
                _txtBaslik, _cmbKategori, _lblTarihBilgi,
                btnKalin, btnItalik, btnAltiCizili, btnYukle, pnlEditorBorder,
                btnEkle, btnGuncelle, btnSil, btnKaydet
            });

            // Alt Durum Çubuğu
            Panel pnlDurum = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.FromArgb(14, 20, 34)
            };
            _lblDurum = new Label
            {
                Text = "Hazır.",
                Location = new Point(20, 7),
                Size = new Size(1020, 18),
                Font = EliteTheme.Mono(12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248)
            };
            pnlDurum.Controls.Add(_lblDurum);

            Controls.AddRange(new Control[] { header, _statToplam, _statFiltre, _statFormat, pnlSol, pnlSag, pnlDurum });
        }

        private void RenderNotRow(Graphics g, NotItem not, Rectangle rowRect, int index, bool secili)
        {
            Color fillCol = secili ? Color.FromArgb(30, 64, 175) : (index % 2 == 0 ? EliteTheme.BgRowEven : EliteTheme.BgRowOdd);
            using (GraphicsPath path = EliteTheme.RoundedRect(rowRect, 8))
            using (SolidBrush br = new SolidBrush(fillCol))
            using (Pen p = new Pen(secili ? EliteTheme.AccentBlue : EliteTheme.BorderSubtle, 1f))
            {
                g.FillPath(br, path);
                g.DrawPath(p, path);
            }

            Color katColor = not.Kategori == "Ders" ? EliteTheme.AccentEmerald :
                             (not.Kategori == "Ödev" ? EliteTheme.AccentAmber : EliteTheme.AccentIndigo);

            Rectangle pillRect = new Rectangle(rowRect.X + 8, rowRect.Y + 8, 56, 18);
            using (GraphicsPath pillPath = EliteTheme.RoundedRect(pillRect, 4))
            using (SolidBrush pillBrush = new SolidBrush(katColor))
            using (Font fPill = EliteTheme.SemiBold(10f))
            {
                g.FillPath(pillBrush, pillPath);
                TextRenderer.DrawText(g, not.Kategori.ToUpper(), fPill, pillRect, Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            using (Font fTitle = EliteTheme.SemiBold(12.5f))
            using (Font fDate = EliteTheme.Mono(11f))
            {
                Rectangle titleRect = new Rectangle(rowRect.X + 70, rowRect.Y + 6, rowRect.Width - 78, 20);
                TextRenderer.DrawText(g, not.Baslik, fTitle, titleRect, EliteTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                Rectangle dateRect = new Rectangle(rowRect.X + 10, rowRect.Y + 30, rowRect.Width - 20, 16);
                TextRenderer.DrawText(g, $"Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}", fDate, dateRect,
                    secili ? Color.FromArgb(191, 219, 254) : EliteTheme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        private void YaziStiliDegistir(FontStyle stil)
        {
            Font mevcut = _rtbIcerik.SelectionFont ?? _rtbIcerik.Font;
            FontStyle yeniStil = mevcut.Style ^ stil;
            _rtbIcerik.SelectionFont = new Font(mevcut.FontFamily, mevcut.Size, yeniStil, GraphicsUnit.Pixel);
        }

        private void YukleVeListele()
        {
            var sonuc = _depo.Yukle();
            DurumYaz(sonuc.Mesaj);
            ListeyiGuncelle();
            if (_filtrelenmisNotlar.Count > 0)
                _lstNotlar.SelectedIndex = 0;
        }

        private void ListeyiGuncelle()
        {
            string aranan = (_txtArama.Text ?? "").Trim().ToLowerInvariant();
            string seciliKategori = string.IsNullOrEmpty(_cmbFiltreKategori.SelectedItem) ? "Tümü" : _cmbFiltreKategori.SelectedItem;

            _filtrelenmisNotlar = _depo.Notlar.Where(n =>
            {
                bool katUygun = seciliKategori == "Tümü" || n.Kategori == seciliKategori;
                bool aramaUygun = string.IsNullOrEmpty(aranan) ||
                                  n.Baslik.ToLowerInvariant().Contains(aranan) ||
                                  n.Icerik.ToLowerInvariant().Contains(aranan);
                return katUygun && aramaUygun;
            }).OrderByDescending(n => n.DuzenlemeTarihi).ToList();

            _lstNotlar.SetItems(_filtrelenmisNotlar);

            if (_statToplam != null)
            {
                _statToplam.Value = $"{_depo.Notlar.Count} Kayıtlı Not";
                _statToplam.Invalidate();
            }
            if (_statFiltre != null)
            {
                _statFiltre.Value = $"{_filtrelenmisNotlar.Count} Gösterilen";
                _statFiltre.Subtitle = $"Kategori: {seciliKategori}";
                _statFiltre.Invalidate();
            }
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_lstNotlar.SelectedIndex < 0 || _lstNotlar.SelectedIndex >= _filtrelenmisNotlar.Count)
                return;

            var secili = _filtrelenmisNotlar[_lstNotlar.SelectedIndex];
            _txtBaslik.Text = secili.Baslik;
            _cmbKategori.Text = secili.Kategori;
            _rtbIcerik.Text = secili.Icerik;
            _lblTarihBilgi.Text = $"Oluşturma: {secili.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}   •   Son Düzenleme: {secili.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}";
        }

        private void FormuTemizle()
        {
            _lstNotlar.SelectedIndex = -1;
            _txtBaslik.Clear();
            _cmbKategori.SelectedIndex = 0;
            _rtbIcerik.Clear();
            _lblTarihBilgi.Text = "Yeni not girişi yapılıyor...";
            DurumYaz("Form temizlendi. Yeni not ekleyebilirsiniz.");
        }

        private void NotEkle()
        {
            if (string.IsNullOrWhiteSpace(_txtBaslik.Text))
            {
                MessageBox.Show("Lütfen not başlığını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var yeniNot = new NotItem
            {
                Baslik = _txtBaslik.Text.Trim(),
                Kategori = string.IsNullOrEmpty(_cmbKategori.SelectedItem) ? "Genel" : _cmbKategori.SelectedItem,
                Icerik = _rtbIcerik.Text,
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };

            _depo.Notlar.Add(yeniNot);
            OtomatikKaydet("Yeni not eklendi ve JSON dosyasına otomatik kaydedildi.");
            ListeyiGuncelle();
            _lstNotlar.SelectedIndex = 0;
        }

        private void NotGuncelle()
        {
            if (_lstNotlar.SelectedIndex < 0 || _lstNotlar.SelectedIndex >= _filtrelenmisNotlar.Count)
            {
                MessageBox.Show("Lütfen güncellenecek notu listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtBaslik.Text))
            {
                MessageBox.Show("Not başlığı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var secili = _filtrelenmisNotlar[_lstNotlar.SelectedIndex];
            secili.Baslik = _txtBaslik.Text.Trim();
            secili.Kategori = _cmbKategori.SelectedItem;
            secili.Icerik = _rtbIcerik.Text;
            secili.DuzenlemeTarihi = DateTime.Now;

            OtomatikKaydet($"'{secili.Baslik}' başlıklı not güncellendi ve kaydedildi.");
            ListeyiGuncelle();
            _lstNotlar.SelectedIndex = 0;
        }

        private void NotSil()
        {
            if (_lstNotlar.SelectedIndex < 0 || _lstNotlar.SelectedIndex >= _filtrelenmisNotlar.Count)
            {
                MessageBox.Show("Lütfen silinecek notu listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var secili = _filtrelenmisNotlar[_lstNotlar.SelectedIndex];
            _depo.Notlar.Remove(secili);
            OtomatikKaydet($"'{secili.Baslik}' başlıklı not silindi.");
            FormuTemizle();
            ListeyiGuncelle();
        }

        private void ManuelKaydet()
        {
            OtomatikKaydet("Tüm notlar notlar.json dosyasına başarıyla serileştirildi.");
        }

        private void OtomatikKaydet(string mesaj)
        {
            try
            {
                _depo.Kaydet();
                DurumYaz($"{mesaj} (Toplam Not: {_depo.Notlar.Count})");
            }
            catch (Exception ex)
            {
                DurumYaz($"Kaydetme hatası: {ex.Message}");
            }
        }

        private void TxtDisaAktar()
        {
            if (_lstNotlar.SelectedIndex < 0 || _lstNotlar.SelectedIndex >= _filtrelenmisNotlar.Count)
            {
                MessageBox.Show("Dışa aktarmak için listeden bir not seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var secili = _filtrelenmisNotlar[_lstNotlar.SelectedIndex];
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"{secili.Baslik.Replace(" ", "_")}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _depo.TxtOlarakDisaAktar(secili, sfd.FileName);
                        DurumYaz($"Not düz metin (.txt) olarak dışa aktarıldı: {Path.GetFileName(sfd.FileName)}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya yazma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DurumYaz(string mesaj)
        {
            if (_lblDurum != null)
                _lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}]  {mesaj}";
        }

        public void CaptureScreenshots(string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            Show();
            Application.DoEvents();

            using (Bitmap bmp1 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp1, new Rectangle(0, 0, Width, Height));
                bmp1.Save(Path.Combine(outputDir, "ekran1.png"), ImageFormat.Png);
            }

            _txtBaslik.Text = "C# Dosya İşlemleri ve JSON Serileştirme Özeti";
            _cmbKategori.Text = "Ders";
            _rtbIcerik.Text = "StreamReader ve StreamWriter sınıfları ile metin dosyası okuma/yazma işlemleri tamamlandı.\n\nSystem.Text.Json ile nesne koleksiyonu (List<NotItem>) diske otomatik serileştiriliyor.";
            NotEkle();
            _txtArama.Text = "JSON";
            Application.DoEvents();

            using (Bitmap bmp2 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp2, new Rectangle(0, 0, Width, Height));
                bmp2.Save(Path.Combine(outputDir, "ekran2.png"), ImageFormat.Png);
            }
        }
    }
}

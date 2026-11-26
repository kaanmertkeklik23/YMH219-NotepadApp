using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services
{
    public class NotDeposu
    {
        private readonly string _dosyaYolu;

        public List<NotItem> Notlar { get; private set; } = new List<NotItem>();

        public NotDeposu(string dosyaYolu)
        {
            _dosyaYolu = dosyaYolu;
        }

        public void Kaydet()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Notlar, options);
            using (StreamWriter sw = new StreamWriter(_dosyaYolu, false, Encoding.UTF8))
            {
                sw.Write(json);
            }
        }

        public (bool Basarili, string Mesaj) Yukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                {
                    OrnekNotlariOlustur();
                    Kaydet();
                    return (true, "Veri dosyası bulunamadı; varsayılan örnek notlar oluşturuldu.");
                }

                string json;
                using (StreamReader sr = new StreamReader(_dosyaYolu, Encoding.UTF8))
                {
                    json = sr.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(json))
                {
                    Notlar = new List<NotItem>();
                    return (true, "Boş not dosyası yüklendi.");
                }

                var yuklenen = JsonSerializer.Deserialize<List<NotItem>>(json);
                Notlar = yuklenen ?? new List<NotItem>();
                return (true, $"{Notlar.Count} adet not başarıyla yüklendi.");
            }
            catch (Exception ex)
            {
                Notlar = new List<NotItem>();
                return (false, $"Not dosyası okunurken hata oluştu (bozuk JSON): {ex.Message}");
            }
        }

        public void TxtOlarakDisaAktar(NotItem not, string hedefYol)
        {
            using (StreamWriter sw = new StreamWriter(hedefYol, false, Encoding.UTF8))
            {
                sw.WriteLine("==========================================");
                sw.WriteLine($"BAŞLIK          : {not.Baslik}");
                sw.WriteLine($"KATEGORİ        : {not.Kategori}");
                sw.WriteLine($"OLUŞTURMA TARİHİ: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
                sw.WriteLine($"DÜZENLEME TARİHİ: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
                sw.WriteLine("==========================================");
                sw.WriteLine();
                sw.WriteLine(not.Icerik);
            }
        }

        private void OrnekNotlariOlustur()
        {
            Notlar = new List<NotItem>
            {
                new NotItem
                {
                    Baslik = "NTP Ders Notları - Serileştirme",
                    Kategori = "Ders",
                    Icerik = "System.Text.Json ile List<NotItem> koleksiyonu JSON formatında diske kaydedilir ve uygulama açılışında otomatik geri yüklenir.",
                    OlusturmaTarihi = DateTime.Now.AddDays(-2),
                    DuzenlemeTarihi = DateTime.Now.AddDays(-1)
                },
                new NotItem
                {
                    Baslik = "Proje Teslim Kontrol Listesi",
                    Kategori = "Ödev",
                    Icerik = "1. JSON Kaydet/Yükle kontrolü\n2. Düz metin (.txt) dışa aktarma\n3. Arama ve kategori filtreleme\n4. GitHub README ve ekran görüntüleri",
                    OlusturmaTarihi = DateTime.Now.AddDays(-1),
                    DuzenlemeTarihi = DateTime.Now.AddHours(-3)
                },
                new NotItem
                {
                    Baslik = "Haftalık Okuma Hedefleri",
                    Kategori = "Kişisel",
                    Icerik = "C# 12 ve .NET 10 yenilikleri, Windows Forms olay yönetimi, dosya akışları (StreamReader / StreamWriter) konularını tekrar et.",
                    OlusturmaTarihi = DateTime.Now.AddHours(-5),
                    DuzenlemeTarihi = DateTime.Now.AddHours(-1)
                }
            };
        }
    }
}

using System;

namespace YMH219_NotepadApp.Models
{
    public class NotItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Kategori { get; set; } = "Genel";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"[{Kategori}] {Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}

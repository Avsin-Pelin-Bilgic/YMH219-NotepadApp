using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string ZenginIcerikRtf { get; set; } = string.Empty;
        public string Kategori { get; set; } = "Genel";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime GuncellemeTarihi { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"[{Kategori}] {Baslik}  ({GuncellemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}

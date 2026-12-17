namespace Restoran_Rezervasyon_örnek.Models
{
    public class SepetKalemi
    {
        public int MenuId { get; set; }
        public string UrunAdi { get; set; }
        public string Kategori { get; set; }
        public string Aciklama { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Adet { get; set; }

        public decimal AraToplam
        {
            get { return BirimFiyat * Adet; }
        }
    }
}

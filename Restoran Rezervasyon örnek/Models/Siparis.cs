using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class Siparis
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        [Required]
        [Range(0, 1000000)]
        public decimal ToplamTutar { get; set; }

        [Required]
        [StringLength(30)]
        public string Durum { get; set; } = "Hazırlanıyor";

        // Hangi kullanıcı verdi?
        public int? KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual Kullanici Kullanici { get; set; }

        // Hangi masaya ait? (İsteğe bağlı / gel-al olursa boş kalabilir)
        public int? MasaId { get; set; }

        [ForeignKey("MasaId")]
        public virtual Masa Masa { get; set; }

        // Bu fişin içindeki ürün satırları (1 Sipariş -> Çok Detay)
        public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; }
    }
}
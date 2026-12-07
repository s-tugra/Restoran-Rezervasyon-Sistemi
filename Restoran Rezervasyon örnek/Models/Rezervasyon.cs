using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class Rezervasyon
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(60)]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(20)]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateTime Tarih { get; set; }

        [Required(ErrorMessage = "Saat zorunludur.")]
        [StringLength(10)]
        public string Saat { get; set; }

        [Required(ErrorMessage = "Kişi sayısı zorunludur.")]
        [Range(1, 20, ErrorMessage = "Kişi sayısı 1 ile 20 arasında olmalıdır.")]
        public int KisiSayisi { get; set; }

        [StringLength(300)]
        public string Not { get; set; }

        [Required]
        [StringLength(20)]
        public string Durum { get; set; } = "Beklemede";

        // İlişkiler (Foreign Keys)
        public int? KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual Kullanici Kullanici { get; set; }

        public int? MasaId { get; set; }

        [ForeignKey("MasaId")]
        public virtual Masa Masa { get; set; }
    }
}
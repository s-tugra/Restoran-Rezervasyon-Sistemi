using System.ComponentModel.DataAnnotations;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(60)]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "E-posta veya kullanıcı adı zorunludur.")]
        [StringLength(100)]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(255)]
        public string Sifre { get; set; }

        [Required]
        [StringLength(20)]
        public string Rol { get; set; }
    }
}
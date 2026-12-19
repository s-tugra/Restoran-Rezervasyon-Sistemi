using System.ComponentModel.DataAnnotations;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class Menu
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100)]
        public string UrunAdi { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Range(0, 100000, ErrorMessage = "Fiyat 0'dan küçük olamaz.")]
        public decimal Fiyat { get; set; }

        [Required(ErrorMessage = "Kategori seçilmelidir.")]
        [StringLength(50)]
        public string Kategori { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        [Required]
        [StringLength(20)]
        public string Durum { get; set; }

        [StringLength(255)]
        public string ResimYolu { get; set; }
    }
}
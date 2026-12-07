using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class SiparisDetay
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SiparisId { get; set; }

        [ForeignKey("SiparisId")]
        public virtual Siparis Siparis { get; set; }

        [Required]
        public int MenuId { get; set; }

        [ForeignKey("MenuId")]
        public virtual Menu Menu { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Adet en az 1 olmalıdır.")]
        public int Adet { get; set; }

        [Required]
        public decimal BirimFiyat { get; set; }
    }
}
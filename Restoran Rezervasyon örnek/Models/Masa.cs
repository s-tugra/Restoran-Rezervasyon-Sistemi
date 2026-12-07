using System.ComponentModel.DataAnnotations;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class Masa
    {
        [Key]
        public int Id { get; set; }
       
        [Required(ErrorMessage = "Masa numarası boş geçilemez.")]
        [Range(1, 50, ErrorMessage = "Masa numarası 1 ile 50 arasında olmalıdır.")]
        public int MasaNumarasi { get; set; }

        [Required(ErrorMessage = "Kapasite zorunludur.")]
        [Range(1, 50, ErrorMessage = "Kapasite 1 ile 50 kişi arasında olmalıdır.")]
        public int Kapasite { get; set; }

        [Required(ErrorMessage = "Bölüm seçilmelidir.")]
        [StringLength(30)]
        public string Bolum { get; set; }

        [Required(ErrorMessage = "Durum seçilmelidir.")]
        [StringLength(20)]
        public string Durum { get; set; }
    

 }
}
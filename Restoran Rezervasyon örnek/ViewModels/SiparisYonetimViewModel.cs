using System;
using System.Collections.Generic;

namespace Restoran_Rezervasyon_örnek.ViewModels {
    public class SiparisSatirViewModel {
        public int SiparisId { get; set; }
        public string MusteriAdi { get; set; }
        public string MasaBilgisi { get; set; }
        public DateTime SiparisTarihi { get; set; }
        public int ToplamUrunAdedi { get; set; }
        public string UrunOzeti { get; set; }
        public decimal ToplamTutar { get; set; }
        public string Durum { get; set; }
    }

    public class SiparisIstatistikViewModel {
        public int ToplamSiparis { get; set; }
        public int HazirlaniyorSayisi { get; set; }
        public int TamamlandiSayisi { get; set; }
        public int IptalSayisi { get; set; }
        public string Arama { get; set; }
        public string SeciliDurum { get; set; }
        public List<SiparisSatirViewModel> Siparisler { get; set; }
    }
}

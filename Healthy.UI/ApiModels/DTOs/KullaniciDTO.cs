namespace Healthy.UI.ApiModels.DTOs
{
    public class KullaniciDTO
    {
        public int UyeId { get; set; } 
        public string UyeAdi { get; set; }
        public string UyeSoyadi { get; set; }
        public string MailAdresi { get; set; }
        public string UyeSifre { get; set; }
        public int UyelikTipiId { get; set; }
        public DateTime UyelikTarihi { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

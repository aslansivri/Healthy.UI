namespace Healthy.UI.ApiModels.Concrete
{
    public class Uye
    {
        public int UyeId { get; set; }

        public string UyeAdi { get; set; }

        public string UyeSoyadi { get; set; }

        public string MailAdresi { get; set; }

        public int UyelikTipiId { get; set; } = 1;

        public DateTime UyelikTarihi { get; set; } = DateTime.Now;

        public string UyeSifre { get; set; }

        public int CreatedBy { get; set; } = 1;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}

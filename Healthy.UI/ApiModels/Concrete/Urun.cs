namespace Healthy.UI.ApiModels.Concrete
{
    public class Urun
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public int CreatedBy { get; set; } = 1;

        public int KategoriId { get; set; }
        public  Kategori Kategori { get; set; }  

        public int UreticiId { get; set; }
        public  Uretici Uretici { get; set; } 
    }
}

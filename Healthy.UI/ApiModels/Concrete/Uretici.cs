namespace Healthy.UI.ApiModels.Concrete
{
    public class Uretici
    {
        public int UreticiId { get; set; }
        public string UreticiAdi { get; set; }

        public List<Urun> Urunler { get; set; }  
    }
}

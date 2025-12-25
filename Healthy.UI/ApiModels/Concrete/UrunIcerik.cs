namespace Healthy.UI.ApiModels.Concrete
{
    public class UrunIcerik
    {
        public int UrunIcerikId { get; set; }

        public int UrunId { get; set; }

        public int IcerikId { get; set; }

        public virtual Urun Urun { get; set; }

        public virtual Icerik Icerik { get; set; }

    }
}

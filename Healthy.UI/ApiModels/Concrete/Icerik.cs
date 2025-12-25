namespace Healthy.UI.ApiModels.Concrete
{
    public class Icerik
    {
        public int IcerikId { get; set; }

        public string IcerikAdi { get; set; }

        public int RiskDurumuId { get; set; }

        public string IcerikBilgi { get; set; }


        public virtual RiskDurumu RiskDurumu { get; set; }

        public virtual List<UrunIcerik> UrunIcerikler { get; set; }

    }
}

namespace Healthy.UI.ApiModels.Concrete
{
    public class RiskDurumu
    {
        public int RiskDurumuId { get; set; }

        public string RiskSeviyesi { get; set; }

        public virtual List<Icerik> Icerikler { get; set; }


    }
}

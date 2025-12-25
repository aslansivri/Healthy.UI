namespace Healthy.UI.ApiModels.DTOs
{
    public class UrunEkleDTO
    {
        public string UrunAdi { get; set; }
        public int KategoriId { get; set; }
        public int UreticiId { get; set; }
        public int CreatedBy { get; set; } = 1;
        public List<int> IcerikIdler { get; set; } = new List<int>(new int[10]);
    }
}

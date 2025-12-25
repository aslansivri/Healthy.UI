namespace Healthy.UI.ApiModels.DTOs
{
    public class UrunDTO
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public int CreatedBy { get; set; } = 1;


        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; } 

        public int UreticiId { get; set; }
        public string UreticiAdi { get; set; }

        public List<IcerikDTO> Icerikler { get; set; } = new List<IcerikDTO>(); // **Boş 
    }
}

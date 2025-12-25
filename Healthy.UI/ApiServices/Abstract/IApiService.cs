using Healthy.UI.ApiModels.DTOs;

namespace Healthy.UI.ApiServices.Abstract
{
    public interface IApiService
    {
        Task<bool> RegisterUserAsync(string ad, string soyad, string email, string password);

        Task<KullaniciDTO> LoginUserAsync(string email, string password);

        Task<List<UrunDTO>> GetUrunlerAsync();

        Task<UrunDTO> GetUrunDetayAsync(int id);

        Task<bool> EkleUrunVeIcerikAsync(UrunEkleDTO urunDto);

        Task<List<KategoriDTO>> GetKategorilerAsync();
        Task<List<UreticiDTO>> GetUreticilerAsync();
        Task<List<IcerikDTO1>> GetIceriklerAsync();

        Task<List<UrunDTO>> GetFavoriUrunlerAsync();

        Task<bool> EkleFavoriAsync(int kullaniciId, int urunId);

        Task<bool> SilFavoriAsync(int kullaniciId, int urunId);

        Task<bool> EkleKaraListeAsync(int kullaniciId, int urunId);
        Task<List<UrunDTO>> GetKaraListeAsync(int kullaniciId);
        Task<bool> SilKaraListeAsync(int kullaniciId, int urunId);


    }
}

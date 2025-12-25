using System.Text.Json;
using System.Text;
using Healthy.UI.ApiModels.DTOs;
using Healthy.UI.ApiServices.Abstract;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;
using Microsoft.AspNetCore.Http;
using Healthy.UI.ApiModels.Concrete;

namespace Healthy.UI.ApiServices.Concrete
{
    public class ApiService:IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<bool> RegisterUserAsync(string ad, string soyad, string email, string password)
        {
            var uyeDTO = new UyeDTO()
            {
                UyeAdi = ad,
                UyeSoyadi = soyad,
                MailAdresi = email,
                UyeSifre = password
            };

            var content = new StringContent(JsonConvert.SerializeObject(uyeDTO), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("http://localhost:5200/api/Uye/register", content);

            return response.IsSuccessStatusCode;
        }

        //public async Task<bool> LoginUserAsync(string email, string password)
        //{
        //    var loginDTO = new
        //    {
        //        Email = email,
        //        Password = password
        //    };

        //    var content = new StringContent(JsonConvert.SerializeObject(loginDTO), Encoding.UTF8, "application/json");

        //    var response = await _httpClient.PostAsync("http://localhost:5200/api/Uye/login", content);

        //    return response.IsSuccessStatusCode; ;
        //}

        public async Task<List<UrunDTO>> GetUrunlerAsync()
        {
            var response = await _httpClient.GetAsync("http://localhost:5200/api/urun");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var urunler = JsonConvert.DeserializeObject<List<UrunDTO>>(json);
                return urunler;
            }
            else
            {
                return new List<UrunDTO>();
            }
            

        }

        public async Task<UrunDTO> GetUrunDetayAsync(int id)
        {
            var response = await _httpClient.GetAsync($"http://localhost:5200/api/Urun/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var urun = JsonConvert.DeserializeObject<UrunDTO>(json);
                return urun;
            }
            return null;
        }

        public async Task<bool> EkleUrunVeIcerikAsync(UrunEkleDTO urunDto)
        {
            var content = new StringContent(JsonConvert.SerializeObject(urunDto), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("http://localhost:5200/api/Urun/EkleUrunVeIcerik", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<List<KategoriDTO>> GetKategorilerAsync()
        {
            var response = await _httpClient.GetStringAsync("http://localhost:5200/api/Kategori/GetAll");
            return JsonConvert.DeserializeObject<List<KategoriDTO>>(response);
        }

        public async Task<List<UreticiDTO>> GetUreticilerAsync()
        {
            var response = await _httpClient.GetStringAsync("http://localhost:5200/api/Uretici/GetAll");
            return JsonConvert.DeserializeObject<List<UreticiDTO>>(response);
        }

        public async Task<List<IcerikDTO1>> GetIceriklerAsync()
        {
            var response = await _httpClient.GetStringAsync("http://localhost:5200/api/Icerik/GetAll");
            var tumIcerikler = JsonConvert.DeserializeObject<List<IcerikDTO>>(response);

           
            return tumIcerikler.Select(i => new IcerikDTO1
            {
                IcerikId = i.IcerikId,
                IcerikAdi = i.IcerikAdi
            }).ToList();
        }

        public async Task<List<UrunDTO>> GetFavoriUrunlerAsync()
        {
            int kullaniciId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId") ?? 0;
            if (kullaniciId == 0) return new List<UrunDTO>();

            var response = await _httpClient.GetStringAsync($"http://localhost:5200/api/Favori/GetFavoriUrunler/{kullaniciId}");
            return JsonConvert.DeserializeObject<List<UrunDTO>>(response);
        }

       public async Task<KullaniciDTO>LoginUserAsync(string email, string password)
        {
            var loginRequest = new
            {
                Email = email,
                Password = password
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(loginRequest), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("http://localhost:5200/api/Uye/login", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                return null; 
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonConvert.DeserializeObject<LoginResponseDTO>(jsonString);

            return loginResponse?.Uye; 
        }

        public async Task<bool> EkleFavoriAsync(int kullaniciId, int urunId)
        {
            var content = new StringContent(JsonConvert.SerializeObject(new { kullaniciId, urunId }),
           Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("http://localhost:5200/api/Favori/EkleFavori", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync(); // **Hata mesajını oku**
                Console.WriteLine($"Favori ekleme hatası: {response.StatusCode} - {errorMessage}");
                return false;
            }

            return true;
        }

        public async Task<bool> SilFavoriAsync(int kullaniciId, int urunId)
        {
            var response = await _httpClient.DeleteAsync($"http://localhost:5200/api/Favori/SilFavori?kullaniciId={kullaniciId}&urunId={urunId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EkleKaraListeAsync(int kullaniciId, int urunId)
        {
            var content = new StringContent(JsonConvert.SerializeObject(new { kullaniciId, urunId }),
                Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("http://localhost:5200/api/KaraListe/EkleKaraListe", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<UrunDTO>> GetKaraListeAsync(int kullaniciId)
        {
            var response = await _httpClient.GetStringAsync($"http://localhost:5200/api/KaraListe/GetKaraListe/{kullaniciId}");
            return JsonConvert.DeserializeObject<List<UrunDTO>>(response);
        }

        public async Task<bool> SilKaraListeAsync(int kullaniciId, int urunId)
        {
            var response = await _httpClient.DeleteAsync($"http://localhost:5200/api/KaraListe/SilKaraListe?kullaniciId={kullaniciId}&urunId={urunId}");
            return response.IsSuccessStatusCode;
        }
    }
}

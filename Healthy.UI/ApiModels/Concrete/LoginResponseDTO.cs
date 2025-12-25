using Healthy.UI.ApiModels.DTOs;

namespace Healthy.UI.ApiModels.Concrete
{
    public class LoginResponseDTO
    {
        public string Message { get; set; } // "Giriş başarılı" mesajını alabilmek için
        public KullaniciDTO Uye { get; set; } // API'den dönen "uye" objesi burada olacak
    }
}

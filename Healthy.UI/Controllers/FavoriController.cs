using Healthy.UI.ApiServices.Abstract;
using Healthy.UI.ApiServices.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.UI.Controllers
{
    [Route("Favori")]
    public class FavoriController : Controller
    {
        private readonly IApiService _apiService;

        public FavoriController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpPost]
        public async Task<IActionResult> EkleFavori(int urunId)
        {
            int kullaniciId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (kullaniciId == 0) return RedirectToAction("Login", "Uye");

            var sonuc = await _apiService.EkleFavoriAsync(kullaniciId, urunId);
            if (sonuc)
            {
                return RedirectToAction("Index", "Favori");
            }

            return BadRequest("Favori eklenirken hata oluştu.");
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var favoriUrunler = await _apiService.GetFavoriUrunlerAsync();
            return View(favoriUrunler);
        }

        [HttpPost("SilFavori")]
        public async Task<IActionResult> SilFavori(int urunId)
        {
            int kullaniciId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (kullaniciId == 0) return RedirectToAction("Login", "Uye");

            var sonuc = await _apiService.SilFavoriAsync(kullaniciId, urunId);
            if (sonuc)
            {
                return RedirectToAction("Index", "Favori");
            }

            return BadRequest("Favori silinirken hata oluştu.");
        }
    }
}

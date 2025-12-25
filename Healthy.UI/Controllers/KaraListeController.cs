using Healthy.UI.ApiServices.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.UI.Controllers
{
    [Route("KaraListe")]
    public class KaraListeController : Controller
    {
        private readonly IApiService _apiService;

        public KaraListeController(IApiService apiService)
        {
            _apiService = apiService;
        }

       
        [HttpPost("EkleKaraListe")]
        public async Task<IActionResult> EkleKaraListe(int urunId)
        {
            int kullaniciId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (kullaniciId == 0) return RedirectToAction("Login", "Uye");

            var sonuc = await _apiService.EkleKaraListeAsync(kullaniciId, urunId);
            if (sonuc)
            {
                return RedirectToAction("Index", "KaraListe");
            }

            return BadRequest("Ürün kara listeye eklenirken hata oluştu.");
        }

       
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            int kullaniciId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (kullaniciId == 0) return RedirectToAction("Login", "Uye");

            var karaListe = await _apiService.GetKaraListeAsync(kullaniciId);
            return View(karaListe);
        }

        
        [HttpPost("SilKaraListe")]
        public async Task<IActionResult> SilKaraListe(int urunId)
        {
            int kullaniciId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (kullaniciId == 0) return RedirectToAction("Login", "Uye");

            var sonuc = await _apiService.SilKaraListeAsync(kullaniciId, urunId);
            if (sonuc)
            {
                return RedirectToAction("Index");
            }

            return BadRequest("Ürün kara listeden silinirken hata oluştu.");
        }
    }
}

using Healthy.UI.ApiModels.DTOs;
using Healthy.UI.ApiServices.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Healthy.UI.Controllers
{
    public class UrunController : Controller
    {
        private readonly IApiService _apiService;

        public UrunController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> GetUrunler()
        {
            var urunler = await _apiService.GetUrunlerAsync();

            return View(urunler);
        }


        public async Task<IActionResult> Detay(int id)
        {
            var urun = await _apiService.GetUrunDetayAsync(id);
            if (urun == null)
            {
                return NotFound();
            }
            return View(urun);
        }

        [HttpGet]
        public async Task<IActionResult> EkleUrun()
        {
            var kategoriler = await _apiService.GetKategorilerAsync();
            var ureticiler = await _apiService.GetUreticilerAsync();
            var icerikler = await _apiService.GetIceriklerAsync();

            ViewBag.Kategoriler = kategoriler?.Select(k => new SelectListItem
            {
                Value = k.KategoriId.ToString(),
                Text = k.KategoriAdi
            }).ToList() ?? new List<SelectListItem>();

            ViewBag.Ureticiler = ureticiler?.Select(u => new SelectListItem
            {
                Value = u.UreticiId.ToString(),
                Text = u.UreticiAdi
            }).ToList() ?? new List<SelectListItem>();

            ViewBag.Icerikler = icerikler?.Select(i => new SelectListItem
            {
                Value = i.IcerikId.ToString(),
                Text = i.IcerikAdi
            }).ToList() ?? new List<SelectListItem>();

            return View(new UrunEkleDTO());
        }

        [HttpPost]
        public async Task<IActionResult> EkleUrun(UrunEkleDTO urunDto)
        {
            if (urunDto.IcerikIdler.Count != 10)
            {
                ModelState.AddModelError("", "Ürün tam olarak 10 içerik içermelidir!");
                return View(urunDto);
            }

            var sonuc = await _apiService.EkleUrunVeIcerikAsync(urunDto);

            if (sonuc)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Ürün eklenirken hata oluştu.");
                return View(urunDto);
            }
        }
    }
}

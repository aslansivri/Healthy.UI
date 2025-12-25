using Healthy.UI.ApiServices.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.UI.Controllers
{
    public class UyeController : Controller
    {
        private readonly IApiService _apiService;

        
        public UyeController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();  
        }


        [HttpPost]
        public async Task<IActionResult> Register(string ad, string soyad, string email, string password)
        {
            bool isSuccessful = await _apiService.RegisterUserAsync(ad, soyad, email, password);

            if (isSuccessful)
            {
                
                return RedirectToAction("Login", "Uye");
            }

            
            ViewBag.Error = "Kayıt başarısız!";
            return View();
        }

        
        [HttpGet]
        public IActionResult Login()
        {
            return View(); 
        }

        
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {

            var kullanici = await _apiService.LoginUserAsync(email, password);

            if (kullanici == null)
            {
                ViewBag.Error = "Geçersiz e-posta veya şifre!";
                return View();
            }

           
            HttpContext.Session.SetInt32("UserId", kullanici.UyeId);
            HttpContext.Session.SetString("UserEmail", kullanici.MailAdresi);

            

            return RedirectToAction("Index", "Home"); 
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Uye");
        }
    }
}

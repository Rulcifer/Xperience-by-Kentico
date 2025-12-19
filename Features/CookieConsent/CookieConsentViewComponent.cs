using Microsoft.AspNetCore.Mvc;
using Kentico.Web.Mvc; // [WAJIB] Untuk ICookieAccessor

namespace Kickstart.Web.Features.CookieConsent
{
    public class CookieConsentViewComponent : ViewComponent
    {
        private readonly ICookieAccessor cookieAccessor;

        public CookieConsentViewComponent(ICookieAccessor cookieAccessor)
        {
            this.cookieAccessor = cookieAccessor;
        }

        public IViewComponentResult Invoke()
        {
            // 1. Ambil nilai cookie "CMSCookieLevel" secara manual
            // Kita gunakan string "CMSCookieLevel" langsung agar tidak error mencari konstanta
            string currentCookieValue = cookieAccessor.Get("CMSCookieLevel");

            // 2. Cek nilainya. 
            // Level 1000 = Visitor (Marketing/All). 
            // Level 0 atau Null = Essential (System).
            int.TryParse(currentCookieValue, out int level);

            // Jika level sudah 1000 (atau lebih), berarti user sudah setuju -> Sembunyikan banner
            if (level >= 1000)
            {
                return Content(string.Empty);
            }

            // Jika belum, tampilkan banner
            return View();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Kentico.Web.Mvc; // [WAJIB] Untuk ICookieAccessor
using System;
using Microsoft.AspNetCore.Http; // Untuk CookieOptions

namespace Kickstart.Web.Features.CookieConsent
{
    public class CookieConsentController : Controller
    {
        private readonly ICookieAccessor cookieAccessor;

        public CookieConsentController(ICookieAccessor cookieAccessor)
        {
            this.cookieAccessor = cookieAccessor;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Agree()
        {
            // 1. Set cookie "CMSCookieLevel" ke nilai "1000"
            // Nilai 1000 memberitahu Kentico untuk menyalakan Tracking Marketing
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddYears(1),
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            cookieAccessor.Set("CMSCookieLevel", "1000", options);

            // 2. Redirect kembali ke halaman asal (Refresh)
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }
    }
}
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // Untuk proteksi halaman

// Namespace Kentico Identity
using CMS.Membership;
using Kentico.Membership;

namespace Kickstart.Web.Features.Account
{
    public class AccountController : Controller
    {
        // Service bawaan ASP.NET Identity
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        // =====================
        // REGISTER
        // =====================
        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Features/Account/Register.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Features/Account/Register.cshtml", model);
            }

            // 1. Buat object User baru
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Enabled = true // Pastikan user langsung aktif
            };

            // 2. Simpan ke Database (Otomatis hash password)
            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // 3. Langsung login setelah daftar
                await signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            // Jika gagal (misal password kurang rumit), tampilkan error
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View("~/Features/Account/Register.cshtml", model);
        }

        // =====================
        // LOGIN
        // =====================
        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Features/Account/Login.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Features/Account/Login.cshtml", model);
            }

            // Cek login (PasswordSignInAsync otomatis cek hash password)
            var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Login gagal. Periksa email atau password.");
            return View("~/Features/Account/Login.cshtml", model);
        }

        // =====================
        // LOGOUT
        // =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
        
            return LocalRedirect("~/");
        }

        // =====================
        // HALAMAN MEMBER (PROTECTED)
        // =====================
        [Authorize] // <--- Atribut Sakti: Hanya user login yang bisa akses
        public IActionResult MemberArea()
        {
            return View("~/Features/Account/MemberArea.cshtml");
        }
    }
}
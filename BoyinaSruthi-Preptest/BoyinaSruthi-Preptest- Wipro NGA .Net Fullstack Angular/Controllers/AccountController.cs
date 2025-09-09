using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoyinaSruthi_Preptest__Wipro_NGA_.Net_Fullstack_Angular_.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager,UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username,string password,string? returnUrl = null)
        {
            if(string.IsNullOrWhiteSpace(username)||string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return View();
            }
            var user = await _userManager.FindByNameAsync(username) ??
                       await _userManager.FindByEmailAsync(username);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid credentials.");
                return View();
            }
            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid credentials.");
                return View();
            }
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (await _userManager.IsInRoleAsync(user, "User"))
                return RedirectToAction("Profile", "User");

            
            return Redirect(returnUrl ?? Url.Action("Profile", "User")!);
        
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}

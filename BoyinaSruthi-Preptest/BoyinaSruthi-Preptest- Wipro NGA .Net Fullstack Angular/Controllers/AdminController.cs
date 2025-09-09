using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;


namespace BoyinaSruthi_Preptest__Wipro_NGA_.Net_Fullstack_Angular_.Controllers
{
    [Authorize(Roles ="Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        public AdminController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<IActionResult> Dashboard()
        {
            var users = _userManager.Users.ToList();
            var model = new List<UserRow>();

            foreach(var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                model.Add(new UserRow
                {
                    UserName = u.UserName ?? "",
                    Email = u.Email ?? "",
                    Roles = string.Join(", ", roles)
                });
            }
            ViewBag.Message = "Welcome, Admin! You have access to the Admin Dashboard.";
            return View(model);
        }
        public class UserRow
        {
            public string UserName { get; set; } = "";
            public string Email { get; set; } = "";
            public string Roles { get; set; } = "";
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}

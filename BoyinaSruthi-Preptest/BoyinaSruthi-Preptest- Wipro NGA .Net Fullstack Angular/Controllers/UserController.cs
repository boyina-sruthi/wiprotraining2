using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace BoyinaSruthi_Preptest__Wipro_NGA_.Net_Fullstack_Angular_.Controllers
{
    [Authorize(Roles ="User")]
    public class UserController : Controller
    {
        public IActionResult Profile()
        {
            ViewBag.Message = "Welcome, User! Here is your profile information.";
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace preptest.Controllers.UserController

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

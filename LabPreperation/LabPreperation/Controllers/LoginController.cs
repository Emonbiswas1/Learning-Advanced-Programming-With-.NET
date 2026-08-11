using Microsoft.AspNetCore.Mvc;

namespace LabPreperation.Controllers
{
    public class LoginController : Controller
    {
       //[Route("Login")]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        //[Route("Login")]
        public IActionResult Login(string username, string password)
        {
            ViewBag.Username = username;
            ViewBag.Password = password;
            return View();
        }
    }
}

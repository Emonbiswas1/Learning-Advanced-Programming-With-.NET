using Microsoft.AspNetCore.Mvc;

namespace LabPreperation.Controllers
{
    [Route("Profile")]
    public class ProfileController : Controller
    {
        [Route("")]
        public IActionResult Index()
        {
            ViewBag.Title = "All Courses";
            return View();
        }
        [Route("details/{id:int}")]
        public IActionResult Details(int id)
        {
            ViewBag.ProfileId = id;
            return View();
        }


       
    }
}

using LabPreperation.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabPreperation.Controllers
{
    public class RegistrationController : Controller
    {
       // [Route("Registration")]
        [HttpGet]
        public IActionResult Registration()
        {
            return View(new Registration());
        }
        //[Route("Registration")]
        [HttpPost]
        public IActionResult Registration(Registration obj)
        {
            if (ModelState.IsValid)  //validation
            { 
                return RedirectToAction("Login", "Home"); //Actionname, Controller name
            }
            return View( obj);
        }
    }
}

using LabTask.Models;
using Microsoft.AspNetCore.Mvc;


namespace LabTask.Controllers
{
    public class PatientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Patient()
        {
            return View(new PatientController());
        }
        [HttpPost]
        public IActionResult Patient(Patient obj)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Login", "Home");
            }

            return View(obj);
        }

    }
}

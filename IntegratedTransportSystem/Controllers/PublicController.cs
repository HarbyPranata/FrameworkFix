using Microsoft.AspNetCore.Mvc;

namespace IntegratedTransportSystem.Controllers
{
    public class PublicController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Tracking()
        {
            return View("Tracking");
        }

        public IActionResult Complaint()
        {
            return View("Complaint");
        }
    }
}
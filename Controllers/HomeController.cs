using Microsoft.AspNetCore.Mvc;

namespace CMCS_MVC_Prototype.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult LecturerDashboard()
        {
            return View();
        }

        public IActionResult NewClaim()
        {
            return View();
        }

        public IActionResult Review()
        {
            return View();
        }
    }
}

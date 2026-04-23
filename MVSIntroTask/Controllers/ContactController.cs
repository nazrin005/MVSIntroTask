using Microsoft.AspNetCore.Mvc;

namespace MVSIntroTask.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

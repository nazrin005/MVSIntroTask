using Microsoft.AspNetCore.Mvc;
using MVSIntroTask.Models;
using System.Diagnostics;

namespace MVSIntroTask.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        
    }
}

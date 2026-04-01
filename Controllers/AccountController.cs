using Microsoft.AspNetCore.Mvc;

namespace IdentityManagerNew.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
    }
}

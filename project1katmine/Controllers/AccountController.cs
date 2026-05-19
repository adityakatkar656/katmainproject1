using Microsoft.AspNetCore.Mvc;

namespace project1katmine.Controllers
{
    public class AccountController : Controller
    {
        // ================= LOGIN =================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendOtp(string mobileNumber)
        {
            Random rnd = new Random();
            int otp = rnd.Next(1000, 9999);

            TempData["otp"] = otp;
            TempData["mobile"] = mobileNumber;

            ViewBag.OTP = otp;
            ViewBag.ShowOtp = true;

            return View("Login");
        }

        [HttpPost]
        public IActionResult VerifyOtp(string enteredOtp)
        {
            string realOtp = TempData["otp"]?.ToString();
            TempData.Keep("otp");

            if (enteredOtp == realOtp)
            {
                return RedirectToAction("Dashboard"); // 🔥 FIXED
            }
            else
            {
                ViewBag.ShowOtp = true;
                ViewBag.Message = "Invalid OTP";
                return View("Login");
            }
        }

        // ================= DASHBOARD =================

        public IActionResult Dashboard()
        {
            ViewBag.Section1Done = HttpContext.Session.GetString("Section1Done") == "true";
            ViewBag.Section2Done = HttpContext.Session.GetString("Section2Done") == "true";

            return View();
        }

        // ================= SECTION 1 =================

        public IActionResult Page1()
        {
            return View();
        }

        public IActionResult CompleteSection1()
        {
            HttpContext.Session.SetString("Section1Done", "true");
            return RedirectToAction("Dashboard");
        }

        // ================= SECTION 2 =================

        public IActionResult Page6()
        {
            return View();
        }

           {
            HttpContext.Session.SetString("Section2Done", "true");
            return RedirectToAction("Dashboard");
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace test12.Controllers
{
    public class testController1 : Controller
    {
        public string Index()
        {
            return "this is my default action!";
        }

        public string Home()
        {
            return "this is the Welcome method...";
        }
    }
}
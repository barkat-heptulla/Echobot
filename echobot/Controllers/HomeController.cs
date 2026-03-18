using System.Diagnostics;
using echobot.Models;
using Microsoft.AspNetCore.Mvc;

namespace echobot.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Trained()
        {

            var mt = new ModelTrainer();
            mt.TrainModel();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GetResponse([FromBody] ChatVM model)
        {
            var cb = new ChatBot();
            var res = cb.getResponse(model.data);
            return Json(res);
        }
        public class ChatVM
        {
            public string data { get; set; }
        }

    }
}

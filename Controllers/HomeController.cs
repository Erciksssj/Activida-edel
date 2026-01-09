using System.Text.Json;
using App1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(
            ILogger<HomeController> logger,
            IConfiguration config,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _config = config;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string RecaptchaToken)
        {
            if (string.IsNullOrEmpty(RecaptchaToken))
            {
                ModelState.AddModelError("", "Valida el reCAPTCHA.");
                return View();
            }

            var secret = _config["Recaptcha:SecretKey"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PostAsync(
                "https://www.google.com/recaptcha/api/siteverify",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["response"] = RecaptchaToken
                })
            );

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RecaptchaResult>(json);

            if (result == null || !result.success)
            {
                ModelState.AddModelError("", "reCAPTCHA inválido.");
                return View();
            }

            ViewBag.Ok = "reCAPTCHA validado correctamente.";
            return View();
        }

        public IActionResult Privacy() => View();

        private class RecaptchaResult
        {
            public bool success { get; set; }
        }
    }
}

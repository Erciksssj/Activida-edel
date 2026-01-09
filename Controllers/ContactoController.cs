using App1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace App1.Controllers
{
    public class ContactoController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AppDbContext _db;

        public ContactoController(IConfiguration config, IHttpClientFactory httpClientFactory, AppDbContext db)
        {
            _config = config;
            _httpClientFactory = httpClientFactory;
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactoVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactoVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var secret = _config["Recaptcha:SecretKey"];
            if (string.IsNullOrWhiteSpace(secret))
            {
                ModelState.AddModelError("", "reCAPTCHA no está configurado (SecretKey faltante).");
                return View(vm);
            }

            // Validar reCAPTCHA con Google
            var client = _httpClientFactory.CreateClient();
            var url = "https://www.google.com/recaptcha/api/siteverify";

            var form = new Dictionary<string, string>
            {
                ["secret"] = secret,
                ["response"] = vm.RecaptchaToken
            };

            var response = await client.PostAsync(url, new FormUrlEncodedContent(form));
            var json = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<RecaptchaResponse>(json);

            if (result == null || !result.success)
            {
                ModelState.AddModelError("", "reCAPTCHA inválido. Intenta de nuevo.");
                return View(vm);
            }

            // OK: Guardar en BD como prueba
            _db.Usuarios.Add(new Usuario { Nombre = vm.Nombre });
            await _db.SaveChangesAsync();

            ViewBag.Ok = "Validación OK. Guardado en BD.";
            ModelState.Clear();
            return View(new ContactoVm());
        }

        private class RecaptchaResponse
        {
            public bool success { get; set; }
            public string hostname { get; set; }
            public string[] errorCodes { get; set; }
        }
    }
}


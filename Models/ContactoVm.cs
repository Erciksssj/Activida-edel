using System.ComponentModel.DataAnnotations;

namespace App1.Models
{
    public class ContactoVm
    {
        [Required]
        public string Nombre { get; set; }

        // Token que manda el reCAPTCHA
        [Required]
        public string RecaptchaToken { get; set; }
    }
}

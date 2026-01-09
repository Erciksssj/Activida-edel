using System.ComponentModel.DataAnnotations;

namespace App1.Models
{
    public class Usuario
    {
        public int Id { get; set; }
       
        [Required]
        public string Nombre { get; set; }

    }
}

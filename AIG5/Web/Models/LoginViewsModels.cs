using System.ComponentModel.DataAnnotations;

namespace Web.Models;

    public class LoginViewModel
    {
        [Required(ErrorMessage = "L'adresse est obligatoire")]
        [EmailAddress(ErrorMessage ="Il faut saisir votre adresse mail")]
        public String Login { get; set; } = "";

        [Required]
        [StringLength(50)]
        [MinLength(3)]
        public String Password { get; set; }=string.Empty;
    }


using System.ComponentModel.DataAnnotations;

namespace Web.Models;

public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [Display(Name = "Prénom")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [Display(Name = "Nom")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string EMail { get; set; } = string.Empty;

        [Display(Name = "Téléphone")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(50, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirmez le mot de passe")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true",
            ErrorMessage = "Vous devez accepter les conditions")]
        public bool AcceptTerms { get; set; }
    }

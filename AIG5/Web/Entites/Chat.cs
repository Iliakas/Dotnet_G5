using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Entites
{
    [Table("Chat")]

    public class Chat : BaseEntity
    {
        [Required]
        public string Text { set; get; } = string.Empty;
        public DateTime DateCreation { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Web.Entites
{
    public class User : BaseEntity
    {
        [MaxLength(200)]
        public string FirstName { get; set; }
        [MaxLength(200)]
        public string LastName { get; set; }
        public string Login { get; set; }
        public string PassWord { get; set; }
    }
}

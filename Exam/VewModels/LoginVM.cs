using System.ComponentModel.DataAnnotations;

namespace Exam.VewModels
{
    public class LoginVM
    {
        [Required]
        public string UserNameOrEmail { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPersisted { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Exam.VewModels
{
    public class RegisterVM
    {
        [MinLength(3)]
        [MaxLength(30)]
        public string FullName { get; set; }
        [MinLength(3)]
        [MaxLength(30)]
        public string UserName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}

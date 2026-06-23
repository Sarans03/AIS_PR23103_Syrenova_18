using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace AIS_PR23103_Syrenova_18
{
    [MetadataType(typeof(EmployeesMetadata))]
    public partial class Employees
    {
        public bool IsValid(out string errorMessage)
        {
            var context = new ValidationContext(this);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(this, context, results, true);

            if (!isValid)
            {
                errorMessage = results.First().ErrorMessage;
                return false;
            }

            errorMessage = "";
            return true;
        }
    }

    public class EmployeesMetadata
    {
        [Required(ErrorMessage = "Фамилия обязательна для заполнения!")]
        [StringLength(50, ErrorMessage = "Фамилия не может быть длиннее 50 символов!")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения!")]
        [StringLength(50, ErrorMessage = "Имя не может быть длиннее 50 символов!")]
        public string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Отчество не может быть длиннее 50 символов!")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Email обязателен для заполнения!")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Логин обязателен для заполнения!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 50 символов!")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Пароль обязателен для заполнения!")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть от 6 до 100 символов!")]
        public string Password { get; set; }
    }
}
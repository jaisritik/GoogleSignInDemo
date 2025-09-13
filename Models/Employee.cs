using System.ComponentModel.DataAnnotations;

namespace GoogleSignInDemo.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z][a-zA-Z\s]*$", ErrorMessage = "Name must start with a capital letter and contain only letters and spaces.")]
        public string Name { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
       
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }
    }
}

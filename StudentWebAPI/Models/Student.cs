using System.ComponentModel.DataAnnotations;

namespace StudentWebAPI.Models
{
    public class Student
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage ="Name is required field")]
        public string Name { get; set; }

        [Range(10,20,ErrorMessage="Age should be between 10 and 20")]
        public int Age {  get; set; }

        [EmailAddress(ErrorMessage ="Department is a required field")]
        public string Email {  get; set; }

    }
}

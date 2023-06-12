using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;


namespace Lab3.Models
{
    public class Student
    {
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Student ID")]
        public int StudentId { get; set; }

        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

       
        public string Password { get; set; }

        [Display(Name = "Description of Student")]
        public string Description { get; set; }
    }
}

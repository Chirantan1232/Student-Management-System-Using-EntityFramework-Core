using System.ComponentModel.DataAnnotations;

namespace Task_Applcation_2.Models
{
    public class Student_Model
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string StudentName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string Gender { get; set; }
        public ICollection<StudentRegistration_Model> StudentSubjects { get; set; } = new List<StudentRegistration_Model>();
    }
}

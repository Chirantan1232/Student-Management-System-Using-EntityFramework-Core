using System.ComponentModel.DataAnnotations;

namespace Task_Applcation_2.Models
{
    public class Subject_Model
    {
        [Key]
        public int SubjectId { get; set; }
        [Required]
        public string SubjectName { get; set; }
        public ICollection<StudentRegistration_Model> StudentSubjects { get; set; } = new List<StudentRegistration_Model>();
    }
}

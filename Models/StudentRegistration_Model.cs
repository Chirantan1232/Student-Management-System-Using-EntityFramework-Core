using System.ComponentModel.DataAnnotations;

namespace Task_Applcation_2.Models
{
    public class StudentRegistration_Model
    {
        [Key]
        public int RegistrationId { get; set; }
        public int StudentId { get; set; }
        public Student_Model Student { get; set; }
        public int SubjectId { get; set; }
        public Subject_Model Subject { get; set; }
    }
}

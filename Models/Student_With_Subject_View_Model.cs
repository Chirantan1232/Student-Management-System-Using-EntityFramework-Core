using System.ComponentModel.DataAnnotations;

namespace Task_Applcation_2.Models
{
    public class Student_With_Subject_View_Model
    {
        public int StudentId { get; set; }
       
        public string StudentName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public List<string> Subjects { get; set; } = new List<String>();
    }
}

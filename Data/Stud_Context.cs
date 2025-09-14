using Microsoft.EntityFrameworkCore;
using Task_Applcation_2.Models;

namespace Task_Applcation_2.Data
{
    public class Stud_Context : DbContext
    {
        public Stud_Context(DbContextOptions<Stud_Context> options) : base(options) { }
        public DbSet<Student_Model>Students { get; set; }
        public DbSet<Subject_Model>Subjects { get; set; }
        public DbSet<StudentRegistration_Model>StudentSubjects { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Applcation_2.Data;
using Task_Applcation_2.Models;

namespace Task_Applcation_2.Controllers
{
    public class StudentController : Controller
    {
        Stud_Context _db;
        public StudentController(Stud_Context db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            var students = await _db.Students.
            Select(s => new Student_With_Subject_View_Model
            {
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                Email = s.Email,
                Address = s.Address,
                Gender = s.Gender,
                Subjects = s.StudentSubjects.Select(m=>m.Subject.SubjectName).ToList(),
            }).ToListAsync();
            return View(students);
        }
        public IActionResult Create()
        {
            ViewBag.Allsubjects = _db.Subjects.ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(Student_Model student,int[] selectsubjectid)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.Allsubjects = _db.Subjects.ToList();
                return View(student);
            }
            if (selectsubjectid != null && selectsubjectid.Length > 0)
            {
                foreach(var sid in selectsubjectid)
                {
                    student.StudentSubjects.Add(new StudentRegistration_Model
                    {
                        SubjectId = sid,
                    });
                }
            }
            _db.Students.Add(student);  
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var stuents = _db.Students.Find(id);
            if(stuents != null)
            {
                _db.Students.Remove(stuents);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _db.Students
                .Include(s => s.StudentSubjects)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            ViewBag.AllSubjects = _db.Subjects.ToList();

            ViewBag.SelectedSubjects = student.StudentSubjects.Select(ss => ss.SubjectId).ToList();

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student_Model student, int[] SelectedSubjectIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllSubjects = _db.Subjects.ToList();
                return View(student);
            }

            var existing = await _db.Students
                .Include(s => s.StudentSubjects)
                .FirstOrDefaultAsync(s => s.StudentId == student.StudentId);

            if (existing == null) return NotFound();

            existing.StudentName = student.StudentName;
            existing.Email = student.Email;
            existing.Gender = student.Gender;
            //existing.Email = student.Email;
            existing.Address = student.Address;

            _db.StudentSubjects.RemoveRange(existing.StudentSubjects);
            if (SelectedSubjectIds?.Any() == true)
            {
                existing.StudentSubjects = SelectedSubjectIds
                    .Select(id => new StudentRegistration_Model { SubjectId = id })
                    .ToList();
            }

            await _db.SaveChangesAsync();
            return RedirectToAction();
        }
    }
}

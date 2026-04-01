using Microsoft.AspNetCore.Mvc;
using WebApplication1.Context;
using WebApplication1.Context.Entities;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentContext _context;
        public StudentController(StudentContext context)
        {
            _context = context;
        }

        public IActionResult GetStudents()
        {
            var students = _context.StudentTable.Where(x => x.isDeleted == false).Select(x => new StudentModel
            {
                Name = x.Name,
                RollNumber = x.RollNumber,
                Email = x.Email,
                Address = x.Address,
            }).ToList();
            // test comment
            
            return View(students);
        }

        public IActionResult StudentForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitStudentForm(StudentModel model)
        {
            if (ModelState.IsValid)
            {
                var studentExist = _context.StudentTable.FirstOrDefault(x => x.Email.Equals(model.Email));
                if (studentExist == null)
                {
                    var addStudent = new Students
                    {
                        Name = model.Name,
                        RollNumber = model.RollNumber,
                        Email = model.Email,
                        Address = model.Address,
                        isDeleted = false
                    };

                    _context.StudentTable.Add(addStudent);
                    _context.SaveChanges();
                }
            }
            return RedirectToAction("GetStudents");
        }
    }
}

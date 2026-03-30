using Microsoft.AspNetCore.Mvc;
using WebApplication1.Context;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly StudentContext _context;
        public EmployeeController(StudentContext context)
        {
            _context = context;
        }
        public IActionResult GetEmployees()
        {
            var students = _context.StudentTable.Where(x => x.isDeleted == false).Select(x => new StudentModel
            {
                Name = x.Name,
                RollNumber = x.RollNumber,
                Email = x.Email,
                Address = x.Address,
            }).ToList();
            
            return View(students);
        }
    }
}

using LabTask_everyday.EF;
using LabTask_everyday.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LabTask_everyday.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly CompanyContext _context;
        public EmployeeController(CompanyContext context)
        {
            _context = context;
        }
        // GET: /Employee/Index
        [HttpGet]
        public IActionResult Index()
        {
            // Eager load related Department
            var employees = _context.Employees.Include(e => e.Department).ToList();
            return View(employees);
        }
        // GET: /Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(),
           "DepartmentId", "DepartmentName");
            return View();
        }
        // POST: /Employee/Create
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            ModelState.Remove("Department");
            if (!ModelState.IsValid)
            {
                // Re-populate SelectList on validation failure
                ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(),
               "DepartmentId", "DepartmentName", employee.DepartmentId);
                return View(employee);
            }
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}

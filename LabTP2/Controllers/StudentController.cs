using LabTP2.Models;
using Microsoft.AspNetCore.Mvc;


namespace UniversityDB.Controllers
{
    public class StudentController : Controller
    {

        private static List<Student> students = new List<Student>();
        private static int nextId = 1;

        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            int currentIndex = students.FindIndex(s => s.Id == id);
            ViewBag.CurrentIndex = currentIndex + 1;
            ViewBag.TotalCount = students.Count;

            ViewData["UseExternalMethod"] = false;

            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.Id = nextId++;
                students.Add(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existing = students.FirstOrDefault(s => s.Id == id);
                if (existing != null)
                {
                    existing.FirstName = student.FirstName;
                    existing.LastName = student.LastName;
                    existing.BirthDate = student.BirthDate;
                    existing.GPA = student.GPA;
                    existing.Address = student.Address;
                    existing.Email = student.Email;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
    }
}
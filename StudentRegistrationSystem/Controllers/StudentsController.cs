using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRegistrationSystem.Data;
using StudentRegistrationSystem.Models;

namespace StudentRegistrationSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .OrderByDescending(s => s.RegistrationDate)
                .ToListAsync();
            return View(students);
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.StudentSubjects)
                .ThenInclude(ss => ss.Subject)
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentId,FirstName,LastName,Email,PhoneNumber,DateOfBirth,Address,City,Country,PostalCode,IsActive")] Student student)
        {
            if (ModelState.IsValid)
            {
                student.RegistrationDate = DateTime.Now;
                _context.Add(student);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentId,FirstName,LastName,Email,PhoneNumber,DateOfBirth,Address,City,Country,PostalCode,RegistrationDate,IsActive")] Student student)
        {
            if (id != student.StudentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Student updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Students/EnrollSubjects/5
        public async Task<IActionResult> EnrollSubjects(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.StudentSubjects)
                .ThenInclude(ss => ss.Subject)
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            var enrolledSubjectIds = student.StudentSubjects.Select(ss => ss.SubjectId).ToList();
            var availableSubjects = await _context.Subjects
                .Where(s => s.IsActive && !enrolledSubjectIds.Contains(s.SubjectId))
                .ToListAsync();

            ViewBag.Student = student;
            ViewBag.EnrolledSubjects = student.StudentSubjects.ToList();
            return View(availableSubjects);
        }

        // POST: Students/EnrollSubject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnrollSubject(int studentId, int subjectId)
        {
            var studentSubject = new StudentSubject
            {
                StudentId = studentId,
                SubjectId = subjectId,
                EnrollmentDate = DateTime.Now,
                Status = "Enrolled"
            };

            _context.StudentSubjects.Add(studentSubject);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Subject enrolled successfully!";

            return RedirectToAction(nameof(EnrollSubjects), new { id = studentId });
        }

        // POST: Students/UnenrollSubject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnenrollSubject(int studentSubjectId, int studentId)
        {
            var studentSubject = await _context.StudentSubjects.FindAsync(studentSubjectId);
            if (studentSubject != null)
            {
                _context.StudentSubjects.Remove(studentSubject);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Subject unenrolled successfully!";
            }

            return RedirectToAction(nameof(EnrollSubjects), new { id = studentId });
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.StudentId == id);
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using UMS.Application.DTOs;
using UMS.Application.Services.Interfaces;

namespace UMS.Web.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;

        public EnrollmentController(IEnrollmentService enrollmentService, ICourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _courseService = courseService;
        }

        public async Task<IActionResult> Index(int studentId)
        {
            var items = await _enrollmentService.GetByStudentIdAsync(studentId);
            ViewBag.StudentId = studentId;
            return View(items);
        }

        public async Task<IActionResult> Create(int studentId)
        {
            var courses = await _courseService.GetAllAsync(); // فرض بر اینه که این متد وجود داره
            ViewBag.Courses = new SelectList(courses, "Id", "Title");
            ViewBag.StudentId = studentId;
            return View(new EnrollmentDto { StudentId = studentId });
        }

        [HttpPost]
        public async Task<IActionResult> Create(EnrollmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                var courses = await _courseService.GetAllAsync();
                ViewBag.Courses = new SelectList(courses, "Id", "Title");
                ViewBag.StudentId = dto.StudentId;
                return View(dto);
            }

            await _enrollmentService.AddAsync(dto);
            return RedirectToAction(nameof(Index), new { studentId = dto.StudentId });
        }

        public async Task<IActionResult> GradeEntry(int id)
        {
            var enrollments = await _enrollmentService.GetByStudentIdAsync(id);
            var item = enrollments.Find(e => e.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> GradeEntry(int id, float grade)
        {
            await _enrollmentService.UpdateGradeAsync(id, grade);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var enrollments = await _enrollmentService.GetByStudentIdAsync(id);
            var item = enrollments.Find(e => e.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _enrollmentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

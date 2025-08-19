using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using UMS.Application.DTOs;
using UMS.Application.Services.Interfaces;
using UMS.Web.ViewModels;

namespace UMS.Web.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IProfessorService _professorService;

        public CourseController(ICourseService courseService, IProfessorService professorService)
        {
            _courseService = courseService;
            _professorService = professorService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _courseService.GetAllAsync();
            return View(items);
        }

        // پر کردن گزینه‌های اساتید (FirstName + " " + LastName)
        private async Task<List<SelectListItem>> BuildProfessorOptionsAsync()
        {
            var profs = await _professorService.GetAllAsync();
            return profs
                .OrderBy(p => p.LastName)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = (p.FirstName + " " + p.LastName).Trim()
                })
                .ToList();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new CourseFormViewModel
            {
                ProfessorOptions = await BuildProfessorOptionsAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ProfessorOptions = await BuildProfessorOptionsAsync();
                return View(vm);
            }

            var dto = new CourseDto
            {
                Title = vm.Title,
                Units = vm.Units!.Value,
                ProfessorId = vm.ProfessorId!.Value
            };

            await _courseService.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _courseService.GetByIdAsync(id);
            if (item == null) return NotFound();

            var vm = new CourseFormViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Units = item.Units,
                ProfessorId = item.ProfessorId,
                ProfessorOptions = await BuildProfessorOptionsAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CourseFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ProfessorOptions = await BuildProfessorOptionsAsync();
                return View(vm);
            }

            var dto = new CourseDto
            {
                Id = vm.Id!.Value,
                Title = vm.Title,
                Units = vm.Units!.Value,
                ProfessorId = vm.ProfessorId!.Value
            };

            await _courseService.UpdateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _courseService.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _courseService.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _courseService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

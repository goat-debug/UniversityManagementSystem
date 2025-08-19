using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UMS.Web.ViewModels
{
    public class CourseFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "عنوان درس الزامی است")]
        public string Title { get; set; }

        [Required(ErrorMessage = "تعداد واحد را وارد کنید")]
        [Range(1, 20, ErrorMessage = "تعداد واحد باید بین 1 تا 20 باشد")]
        public int? Units { get; set; }

        [Required(ErrorMessage = "انتخاب استاد الزامی است")]
        public int? ProfessorId { get; set; }

        // برای Dropdown اساتید
        public List<SelectListItem> ProfessorOptions { get; set; } = new();
    }
}

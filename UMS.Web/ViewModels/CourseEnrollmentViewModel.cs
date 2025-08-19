using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UMS.Web.ViewModels
{
    public class CourseEnrollmentViewModel
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public List<int> SelectedCourseIds { get; set; }

        public List<SelectListItem> AvailableCourses { get; set; }

        public string StudentFullName { get; set; }
    }
}

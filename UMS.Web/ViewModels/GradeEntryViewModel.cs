using System.ComponentModel.DataAnnotations;

namespace UMS.Web.ViewModels
{
    public class GradeEntryViewModel
    {
        public int EnrollmentId { get; set; }

        public string StudentName { get; set; }

        public string CourseTitle { get; set; }

        [Range(0, 20)]
        public float Grade { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace UMS.Web.ViewModels
{
    public class CourseViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Range(1, 5)]
        public int Units { get; set; }

        [Required]
        public int ProfessorId { get; set; }

        public string ProfessorName { get; set; }
    }
}

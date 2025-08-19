using System.ComponentModel.DataAnnotations;

namespace UMS.Web.ViewModels
{
    public class StudentViewModel
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string StudentNumber { get; set; }

        public string Major { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace UMS.Web.ViewModels
{
    public class ProfessorViewModel
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}

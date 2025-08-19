using System.Collections.Generic;
using UMS.Domain.Common;
using UMS.Domain.Entities;

namespace UMS.Domain.Entities
{
    public class Professor : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}

using System.Collections.Generic;
using UMS.Domain.Common;
using UMS.Domain.Entities;

namespace UMS.Domain.Entities
{
    public class Student : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string StudentNumber { get; set; }
        public string Major { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}

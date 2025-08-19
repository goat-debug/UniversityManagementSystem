using System.Collections.Generic;
using UMS.Domain.Common;
using UMS.Domain.Entities;

namespace UMS.Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Title { get; set; }
        public int Units { get; set; }

        public int ProfessorId { get; set; }
        public Professor Professor { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}

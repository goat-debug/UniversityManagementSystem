using UMS.Domain.Common;
using UMS.Domain.Entities;

namespace UMS.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public float? Grade { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}

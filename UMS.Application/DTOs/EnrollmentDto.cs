using System;

namespace UMS.Application.DTOs
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public float? Grade { get; set; }

        public string StudentName { get; set; }
        public string CourseTitle { get; set; }
    }
}
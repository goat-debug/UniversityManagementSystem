using System;

namespace UMS.Application.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Units { get; set; }
        public int ProfessorId { get; set; }
        public string ProfessorName { get; set; }
    }
}
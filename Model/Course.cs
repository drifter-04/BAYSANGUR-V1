namespace Baysangur.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public string Status { get; set; }
    }
}
namespace Baysangur.Models
{
    public class Lesson
    {
        public int LessonID { get; set; }
        public int CourseID { get; set; }
        public string LessonName { get; set; }
        public int? DurationMinutes { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string? CourseName { get; set; }
    }
}
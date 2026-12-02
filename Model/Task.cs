
namespace BAYSANGUR_V1._0.Model
{
    public class Task
    {
        public int TaskID { get; set; }
        public int? CourseID { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority {  get; set; }
        public bool IsCompleted {  get; set; }
        public int? LessonID { get; set; }
    }
}

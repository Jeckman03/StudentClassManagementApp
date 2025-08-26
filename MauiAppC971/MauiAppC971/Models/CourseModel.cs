

namespace C971.Models
{
    public class CourseModel : BaseModel
    {
        public int TermId { get; set; }
        public string CourseName { get; set; }
        public DateTime CourseStartDate { get; set; }
        public DateTime CourseEndDate { get; set; }
        public string CourseStatus { get; set; }
        public int InstructorId { get; set; }
        public string Notes { get; set; } = "";
        public int PAId { get; set; }
        public int OAId { get; set; }
    }
}

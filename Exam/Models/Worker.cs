using Exam.Models.Common;

namespace Exam.Models
{
    public class Worker:BaseEntity
    {
        public string Image { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Description { get; set; }
    }
}

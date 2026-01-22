namespace Exam.Areas.Admin.ViewModels
{
    public class CreateWorkerVM
    {
        public IFormFile ImageFile { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Description { get; set; }
    }
}

namespace Exam.Areas.Admin.ViewModels
{
    public class UpdateWorkerVM
    {
        public string Image {  get; set; }
        public IFormFile? ImageFile { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Description { get; set; }
    }
}

using Exam.Areas.Admin.ViewModels;
using Exam.DAL.Contexts;
using Exam.Models;
using Exam.Utilities.Enums;
using Exam.Utilities.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Exam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class WorkerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public WorkerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<GetWorkerVM> workerVMs = await _context.Workers.Select(w=>new GetWorkerVM
            {
                Id = w.Id,
                Name = w.Name,
                Designation = w.Designation,
                Image = w.Image
            }).ToListAsync();   
           
            return View(workerVMs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateWorkerVM createWorkerVM)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }

            if (!createWorkerVM.ImageFile.ValidateType("image/"))
            {
                ModelState.AddModelError("ImageFile","Wrong format. Must be an image");
                return View();
            }
            if (createWorkerVM.ImageFile.ValidateSize(FileSize.MB, 2))
            {
                ModelState.AddModelError("ImageFile", "Image must be less than or equal to 2MB");
                return View();
            }

            Worker worker = new Worker()
            {
                Name = createWorkerVM.Name,
                Designation = createWorkerVM.Designation,
                Description = createWorkerVM.Description,
                Image = await createWorkerVM.ImageFile.CreateFile(_env.WebRootPath, "assets", "images")
            };

            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id == null || id<1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }
            UpdateWorkerVM updateWorkerVM = new UpdateWorkerVM()
            {
                Name = worker.Name,
                Designation = worker.Designation,
                Description = worker.Description,
                Image = worker.Image
            };
            return View(updateWorkerVM);
        }

        [HttpPost]

        public async Task<IActionResult> Update(int id, UpdateWorkerVM updateWorkerVM)
        {

            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(updateWorkerVM);
            }
            if (updateWorkerVM.ImageFile != null)
            {
                if (!updateWorkerVM.ImageFile.ValidateType("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Wrong format. Must be an image");
                    return View();
                }
                if (updateWorkerVM.ImageFile.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError("ImageFile", "Image must be less than or equal to 2MB");
                    return View();
                }

                string filename = await updateWorkerVM.ImageFile.CreateFile(_env.WebRootPath, "assets", "images");
                worker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                worker.Image = filename;
            }

            worker.Name = updateWorkerVM.Name;
            worker.Description = updateWorkerVM.Description;
            worker.Designation = updateWorkerVM.Designation;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {

            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }

            worker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}

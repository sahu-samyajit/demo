using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TestForm.Data;
using TestForm.Models;

namespace TestForm.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;


        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index0()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // GET
        public async Task<IActionResult> RegistrationForm()
        {
            await LoadDropdowns();
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrationForm(StudentDetails model)
        {
            ModelState.Remove("State");
            ModelState.Remove("District");
            ModelState.Remove("Course");
            ModelState.Remove("Branch");
            ModelState.Remove("PassportPhoto");
            ModelState.Remove("DocumentPath");
            ModelState.Remove("AadhaarPath");

            if (model.PassportPhotorFile != null)
            {
                var ext = Path.GetExtension(model.PassportPhotorFile.FileName).ToLower();

                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    ModelState.AddModelError("PassportPhotorFile",
                        "Only JPG, JPEG and PNG files are allowed.");
                }
            }

            if (model.AadhaarFile != null)
            {
                var ext = Path.GetExtension(model.AadhaarFile.FileName).ToLower();

                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    ModelState.AddModelError("AadhaarFile",
                        "Only JPG, JPEG and PNG files are allowed.");
                }
            }

            if (model.DocumentFile != null)
            {
                var ext = Path.GetExtension(model.DocumentFile.FileName).ToLower();

                if (ext != ".pdf")
                {
                    ModelState.AddModelError("DocumentFile",
                        "Only PDF files are allowed.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            model.PassportPhoto = await UploadFileAsync(model.PassportPhotorFile, "PassportPhoto");

            model.AadhaarPath = await UploadFileAsync(model.AadhaarFile, "Aadhaar");

            model.DocumentPath = await UploadFileAsync(model.DocumentFile, "Documents");

            _context.StudentDetails.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "form submitted successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> StudentList()
        {
            var students = await _context.StudentDetails
                .Include(x => x.State)
                .Include(x => x.District)
                .Include(x => x.Course)
                .Include(x => x.Branch)
                .ToListAsync();
            return View(students);
        }
        public async Task<IActionResult> Index()
        {
            //var students = await _context.StudentDetails
            //    .Include(x => x.State)
            //    .Include(x => x.District)
            //    .Include(x => x.Course)
            //    .Include(x => x.Branch)
            //    .ToListAsync();

            return View();
        }

        private async Task LoadDropdowns()
        {
            ViewBag.StateList = await _context.MasterStates
                .Where(x => x.IsActive)
                .OrderBy(x => x.StateName)
                .Select(x => new SelectListItem
                {
                    Value = x.StateId.ToString(),
                    Text = x.StateName
                }).ToListAsync();

            ViewBag.CourseList = await _context.MasterCourses
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new SelectListItem
                {
                    Value = x.CourseId.ToString(),
                    Text = x.CourseName
                }).ToListAsync();

            ViewBag.DistrictList = new List<SelectListItem>();

            ViewBag.BranchList = new List<SelectListItem>();
        }

        public async Task<JsonResult> GetDistricts(int stateId)
        {
            var districts = await _context.MasterDistricts
                .Where(x => x.StateId == stateId && x.IsActive)
                .OrderBy(x => x.DistrictName)
                .Select(x => new
                {
                    value = x.DistrictId,
                    text = x.DistrictName
                })
                .ToListAsync();

            return Json(districts);
        }

        public async Task<JsonResult> GetBranches(int courseId)
        {
            var branches = await _context.MasterBranches
                .Where(x => x.CourseId == courseId && x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new
                {
                    value = x.BranchId,
                    text = x.BranchName
                })
                .ToListAsync();

            return Json(branches);
        }

        private async Task<string> UploadFileAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", folderName);

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            string filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(folderName, fileName).Replace("\\", "/");
        }
    }
}

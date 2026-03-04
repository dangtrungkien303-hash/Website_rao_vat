using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSiteRaoVat_Backend.Data;
using WebSiteRaoVat_Backend.Models;

namespace WebSiteRaoVat_Backend.Controllers
{
    public class PostController : Controller
    {
        private readonly WebSiteRaoVatContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public PostController(WebSiteRaoVatContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var posts = await _context.Posts.Include(p => p.Images).ToListAsync();
            return View(posts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Post post, List<IFormFile> imageFiles)
        {
            // Sửa từ IDUser -> IdUser và IDCategory -> IdCategory theo lỗi CS1061
            post.IdUser = 1;
            post.IdCategory = 1;
            post.CreatedAt = DateTime.Now;

            // Loại bỏ các kiểm tra ràng buộc điều hướng để ModelState hợp lệ
            ModelState.Remove("IdUserNavigation");
            ModelState.Remove("IdCategoryNavigation");
            ModelState.Remove("Images");

            if (ModelState.IsValid)
            {
                _context.Add(post);
                await _context.SaveChangesAsync();

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    string folder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "do-noi-that");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    foreach (var file in imageFiles)
                    {
                        string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                        string filePath = Path.Combine(folder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Chú ý lỗi CS0117: Kiểm tra chính xác tên thuộc tính trong Model Image
                        _context.Images.Add(new Image
                        {
                            NameImg = file.FileName,
                            PathIMG = "/uploads/do-noi-that/" + fileName, // Thử PathImg hoặc PathImg
                            IdPost = post.IdPost // Sửa từ IDPost -> IdPost
                        });
                    }
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }
    }
}
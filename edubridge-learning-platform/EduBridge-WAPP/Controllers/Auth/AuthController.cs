using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduBridge_WAPP.Data;
using EduBridge_WAPP.Models.Auth;
using System.Security.Cryptography;
using System.Text;

namespace EduBridge_WAPP.Controllers.Auth
{
    // ============================================================
    // AuthController.cs
    // OWNED BY: Bimal Raj Poudel (Module 1)
    // ============================================================
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AuthController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ── Helpers ─────────────────────────────────────────────

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        private bool IsLoggedIn() =>
            !string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail"));

        private void SetSession(User user, string roleName)
        {
            HttpContext.Session.SetInt32("UserId",   user.UserId);
            HttpContext.Session.SetString("UserName",  user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole",  roleName);
            HttpContext.Session.SetString("UserPhoto",
                user.ProfilePhoto ?? "/img/default-avatar.png");
        }

        // ── LOGIN ────────────────────────────────────────────────

        [HttpGet]
        public IActionResult Login()
        {
            if (IsLoggedIn()) return RedirectToDashboard();
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var hash = HashPassword(model.Password);
            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == model.Email
                                       && u.PasswordHash == hash
                                       && u.IsActive);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty,
                    "Incorrect email or password. Please try again.");
                return View(model);
            }

            SetSession(user, user.Role!.RoleName);
            return RedirectToDashboard();
        }

        // ── REGISTER ─────────────────────────────────────────────

        [HttpGet]
        public IActionResult Register()
        {
            if (IsLoggedIn()) return RedirectToDashboard();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Check duplicate email
            bool emailExists = await _db.Users
                .AnyAsync(u => u.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Email",
                    "An account with this email already exists.");
                return View(model);
            }

            // Only allow Student (1) or Educator (2) from register page
            if (model.RoleId != 1 && model.RoleId != 2)
                model.RoleId = 1;

            var user = new User
            {
                FullName     = model.FullName.Trim(),
                Email        = model.Email.Trim().ToLower(),
                PasswordHash = HashPassword(model.Password),
                RoleId       = model.RoleId,   // 1 = Student, 2 = Educator
                IsActive     = true,
                CreatedAt    = DateTime.Now,
                EmailNotifications = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // Load role name and log in immediately
            var role = await _db.Roles.FindAsync(model.RoleId);
            SetSession(user, role!.RoleName);

            TempData["Success"] = "Welcome to EduBridge, " + user.FullName + "!";
            return RedirectToAction("Index", "Home");
        }

        // ── FORGOT PASSWORD ───────────────────────────────────────

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Check if email exists (don't reveal whether it does)
            var exists = await _db.Users.AnyAsync(u => u.Email == model.Email);

            // Always show confirmation (security best practice)
            model.EmailSent = true;
            return View(model);
        }

        // ── PROFILE ───────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return RedirectToAction("Login");

            var vm = new ProfileViewModel
            {
                UserId             = user.UserId,
                FullName           = user.FullName,
                Email              = user.Email,
                Bio                = user.Bio,
                ProfilePhoto       = user.ProfilePhoto,
                EmailNotifications = user.EmailNotifications,
                RoleName           = user.Role?.RoleName
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            // Remove PhotoUpload from validation — it's optional
            ModelState.Remove("PhotoUpload");
            ModelState.Remove("ProfilePhoto");
            ModelState.Remove("RoleName");

            if (!ModelState.IsValid) return View(model);

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return RedirectToAction("Login");

            // Handle photo upload
            if (model.PhotoUpload != null && model.PhotoUpload.Length > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(model.PhotoUpload.FileName).ToLower();

                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("PhotoUpload",
                        "Only JPG, PNG, GIF and WEBP files are allowed.");
                    return View(model);
                }

                if (model.PhotoUpload.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("PhotoUpload",
                        "Photo must be smaller than 2 MB.");
                    return View(model);
                }

                // Delete old photo if not default
                if (!string.IsNullOrEmpty(user.ProfilePhoto)
                    && !user.ProfilePhoto.Contains("default-avatar"))
                {
                    var oldPath = Path.Combine(_env.WebRootPath,
                        user.ProfilePhoto.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                // Save new photo
                var fileName  = $"user_{userId}_{DateTime.Now.Ticks}{ext}";
                var savePath  = Path.Combine(_env.WebRootPath, "uploads", "profiles", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

                using var stream = new FileStream(savePath, FileMode.Create);
                await model.PhotoUpload.CopyToAsync(stream);

                user.ProfilePhoto = $"/uploads/profiles/{fileName}";
                HttpContext.Session.SetString("UserPhoto", user.ProfilePhoto);
            }

            user.FullName           = model.FullName.Trim();
            user.Email              = model.Email.Trim().ToLower();
            user.Bio                = model.Bio?.Trim();
            user.EmailNotifications = model.EmailNotifications;

            await _db.SaveChangesAsync();

            HttpContext.Session.SetString("UserName",  user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }

        // ── LOGOUT ───────────────────────────────────────────────

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out.";
            return RedirectToAction("Index", "Home");
        }

        // ── ACCESS DENIED ─────────────────────────────────────────

        public IActionResult AccessDenied()
        {
            return View();
        }

        // ── HELPER: redirect based on role ───────────────────────

        private IActionResult RedirectToDashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role switch
            {
                "Educator"      => RedirectToAction("Dashboard", "Educator"),
                "Administrator" => RedirectToAction("Dashboard", "Admin"),
                _               => RedirectToAction("Dashboard", "Student")
            };
        }
    }
}

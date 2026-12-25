using EduBridge_WAPP.Data;
using EduBridge_WAPP.Models.Admin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EduBridge_WAPP.Controllers.Admin
{
    // ============================================================
    // AdminController.cs
    // OWNED BY: Utsab Chettri (Module 4)
    // ============================================================
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        // Role ids come from the Roles table: 1 = Student, 2 = Educator, 3 = Administrator
        private const int StudentRoleId = 1;
        private const int EducatorRoleId = 2;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ------------------------------------------------------------
        // ACCESS CHECK: runs before every action in this controller.
        // Only a logged-in Administrator may open the admin pages.
        // ------------------------------------------------------------
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var actionName = context.ActionDescriptor.RouteValues["action"];
            var role = context.HttpContext.Session.GetString("UserRole");

            if (role != "Administrator" && actionName != "MockLogin")
            {
                // MOCK — REPLACE AFTER MERGE: redirect to Bimal's real login page: Redirect("/Auth/Login")
                context.Result = RedirectToAction("MockLogin");
            }

            base.OnActionExecuting(context);
        }

        // MOCK — REPLACE AFTER MERGE: Bimal's login will set these session values. Delete this action then.
        public IActionResult MockLogin()
        {
            HttpContext.Session.SetString("UserRole", "Administrator");
            HttpContext.Session.SetString("UserName", "Administrator");
            HttpContext.Session.SetInt32("UserId", 1);
            return RedirectToAction("Dashboard");
        }

        // ============================================================
        // 1. DASHBOARD
        // ============================================================
        public IActionResult Dashboard()
        {
            ViewBag.UserCount = _db.Users.Count();
            ViewBag.StudentCount = _db.Users.Count(u => u.RoleId == StudentRoleId);
            ViewBag.EducatorCount = _db.Users.Count(u => u.RoleId == EducatorRoleId);
            ViewBag.CourseCount = _db.Courses.Count();
            ViewBag.PublishedCount = _db.Courses.Count(c => c.Status == "Published");
            ViewBag.SubmissionCount = _db.AssignmentSubmissions.Count();
            ViewBag.ThreadCount = _db.DiscussionThreads.Count();

            var recentLogs = _db.AdminLogs
                .OrderByDescending(l => l.LoggedAt)
                .Take(5)
                .ToList();

            return View(recentLogs);
        }

        // ============================================================
        // 2. USER MANAGEMENT (all users)
        // ============================================================
        public IActionResult UserManagement()
        {
            ViewBag.Roles = _db.Roles.ToDictionary(r => r.RoleId, r => r.RoleName);
            var users = _db.Users.OrderBy(u => u.UserId).ToList();
            return View(users);
        }

        // ============================================================
        // 3. STUDENT MANAGEMENT
        // ============================================================
        public IActionResult StudentManagement()
        {
            var students = _db.Users.Where(u => u.RoleId == StudentRoleId).OrderBy(u => u.UserId).ToList();
            return View(students);
        }

        // ============================================================
        // 4. EDUCATOR MANAGEMENT
        // ============================================================
        public IActionResult EducatorManagement()
        {
            var educators = _db.Users.Where(u => u.RoleId == EducatorRoleId).OrderBy(u => u.UserId).ToList();
            return View(educators);
        }

        // Activate / deactivate any user (used by the three pages above)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleUserStatus(int id, string? returnTo)
        {
            var user = _db.Users.Find(id);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(SafeReturn(returnTo));
            }

            if (user.UserId == CurrentAdminId())
            {
                TempData["Error"] = "You cannot deactivate your own account.";
                return RedirectToAction(SafeReturn(returnTo));
            }

            user.IsActive = !user.IsActive;
            LogAction("Changed user status", $"User {user.UserId} active status was changed to {user.IsActive}");
            _db.SaveChanges();

            TempData["Message"] = $"{user.FullName} is now " + (user.IsActive ? "active." : "inactive.");
            return RedirectToAction(SafeReturn(returnTo));
        }

        // ============================================================
        // 5. COURSE MONITORING
        // ============================================================
        public IActionResult CourseMonitoring()
        {
            ViewBag.UserNames = _db.Users.ToDictionary(u => u.UserId, u => u.FullName);
            var courses = _db.Courses.OrderBy(c => c.CourseId).ToList();
            return View(courses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleCourseStatus(int id)
        {
            var course = _db.Courses.Find(id);
            if (course == null)
            {
                TempData["Error"] = "Course not found.";
                return RedirectToAction("CourseMonitoring");
            }

            course.Status = course.Status == "Published" ? "Draft" : "Published";
            course.UpdatedAt = DateTime.Now;
            LogAction("Changed course status", $"Course {course.CourseId} status was changed to {course.Status}");
            _db.SaveChanges();

            TempData["Message"] = $"Course \"{course.Title}\" is now {course.Status}.";
            return RedirectToAction("CourseMonitoring");
        }

        // ============================================================
        // 6. CONTENT MANAGEMENT (learning materials)
        // ============================================================
        public IActionResult ContentManagement()
        {
            ViewBag.CourseTitles = _db.Courses.ToDictionary(c => c.CourseId, c => c.Title);
            var materials = _db.LearningMaterials.OrderBy(m => m.LearningMaterialId).ToList();
            return View(materials);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteMaterial(int id)
        {
            var material = _db.LearningMaterials.Find(id);
            if (material == null)
            {
                TempData["Error"] = "Material not found.";
                return RedirectToAction("ContentManagement");
            }

            _db.LearningMaterials.Remove(material);
            LogAction("Deleted material", $"Material {material.LearningMaterialId} \"{material.Title}\" was deleted");
            _db.SaveChanges();

            TempData["Message"] = "Material deleted.";
            return RedirectToAction("ContentManagement");
        }

        // ============================================================
        // 7. DISCUSSION MONITORING
        // ============================================================
        public IActionResult DiscussionMonitoring()
        {
            ViewBag.UserNames = _db.Users.ToDictionary(u => u.UserId, u => u.FullName);
            ViewBag.PostCounts = _db.DiscussionPosts
                .GroupBy(p => p.DiscussionThreadId)
                .Select(g => new { ThreadId = g.Key, Total = g.Count() })
                .ToList()
                .ToDictionary(x => x.ThreadId, x => x.Total);

            var threads = _db.DiscussionThreads.OrderByDescending(t => t.CreatedAt).ToList();
            return View(threads);
        }

        // Hide or show a thread (IsActive)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleThreadStatus(int id)
        {
            var thread = _db.DiscussionThreads.Find(id);
            if (thread == null)
            {
                TempData["Error"] = "Thread not found.";
                return RedirectToAction("DiscussionMonitoring");
            }

            thread.IsActive = !thread.IsActive;
            LogAction("Changed thread status", $"Thread {thread.DiscussionThreadId} active status was changed to {thread.IsActive}");
            _db.SaveChanges();

            TempData["Message"] = "Thread is now " + (thread.IsActive ? "visible." : "hidden.");
            return RedirectToAction("DiscussionMonitoring");
        }

        // Delete a thread together with its posts
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteThread(int id)
        {
            var thread = _db.DiscussionThreads.Find(id);
            if (thread == null)
            {
                TempData["Error"] = "Thread not found.";
                return RedirectToAction("DiscussionMonitoring");
            }

            var posts = _db.DiscussionPosts.Where(p => p.DiscussionThreadId == id).ToList();
            _db.DiscussionPosts.RemoveRange(posts);
            _db.DiscussionThreads.Remove(thread);
            LogAction("Deleted thread", $"Thread {thread.DiscussionThreadId} \"{thread.Title}\" and {posts.Count} post(s) were deleted");
            _db.SaveChanges();

            TempData["Message"] = "Thread deleted.";
            return RedirectToAction("DiscussionMonitoring");
        }

        // ============================================================
        // 8. REPORTS AND STATISTICS
        // ============================================================
        public IActionResult Reports()
        {
            var roles = _db.Roles.ToDictionary(r => r.RoleId, r => r.RoleName);

            var model = new ReportViewModel
            {
                UsersByRole = _db.Users
                    .GroupBy(u => u.RoleId)
                    .Select(g => new { RoleId = g.Key, Total = g.Count() })
                    .ToList()
                    .ToDictionary(x => RoleName(roles, x.RoleId), x => x.Total),

                CoursesByStatus = _db.Courses
                    .GroupBy(c => c.Status)
                    .Select(g => new { Status = g.Key, Total = g.Count() })
                    .ToList()
                    .ToDictionary(x => x.Status, x => x.Total),

                SubmissionsByStatus = _db.AssignmentSubmissions
                    .GroupBy(s => s.Status)
                    .Select(g => new { Status = g.Key, Total = g.Count() })
                    .ToList()
                    .ToDictionary(x => x.Status, x => x.Total),

                TotalEnrolments = _db.Enrolments.Count(),
                TotalQuizAttempts = _db.QuizAttempts.Count(),
                TotalThreads = _db.DiscussionThreads.Count(),
                TotalAdminActions = _db.AdminLogs.Count()
            };

            return View(model);
        }

        // ============================================================
        // 9. SYSTEM SETTINGS (list + edit with validation)
        // ============================================================
        public IActionResult SystemSettings()
        {
            var settings = _db.SystemSettings.OrderBy(s => s.SystemSettingId).ToList();
            return View(settings);
        }

        public IActionResult EditSetting(int id)
        {
            var setting = _db.SystemSettings.Find(id);
            if (setting == null)
            {
                return NotFound();
            }
            return View(setting);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSetting(SystemSetting model)
        {
            var setting = _db.SystemSettings.Find(model.SystemSettingId);
            if (setting == null)
            {
                return NotFound();
            }

            // Extra rule: MaintenanceMode can only be true or false
            string newValue = (model.SettingValue ?? string.Empty).Trim();
            if (setting.SettingKey == "MaintenanceMode" && newValue != "true" && newValue != "false")
            {
                ModelState.AddModelError(nameof(model.SettingValue), "MaintenanceMode must be true or false");
            }

            if (!ModelState.IsValid)
            {
                model.SettingKey = setting.SettingKey;
                model.Description = setting.Description;
                return View(model);
            }

            string oldValue = setting.SettingValue;
            setting.SettingValue = newValue;
            LogAction("Changed setting", $"Setting {setting.SettingKey} changed from \"{oldValue}\" to \"{newValue}\"");
            _db.SaveChanges();

            TempData["Message"] = $"Setting {setting.SettingKey} was saved.";
            return RedirectToAction("SystemSettings");
        }

        // ============================================================
        // HELPERS
        // ============================================================
        private int CurrentAdminId()
        {
            // MOCK — REPLACE AFTER MERGE: use the real logged-in user id from Bimal's login
            return HttpContext.Session.GetInt32("UserId") ?? 1;
        }

        // Adds one row to AdminLogs (the caller must call SaveChanges afterwards)
        private void LogAction(string action, string details)
        {
            _db.AdminLogs.Add(new AdminLog
            {
                AdminUserId = CurrentAdminId(),
                Action = action,
                Details = details,
                LoggedAt = DateTime.Now
            });
        }

        // Only allow redirects back to our own list pages
        private static string SafeReturn(string? returnTo)
        {
            switch (returnTo)
            {
                case "StudentManagement": return "StudentManagement";
                case "EducatorManagement": return "EducatorManagement";
                default: return "UserManagement";
            }
        }

        private static string RoleName(Dictionary<int, string> roles, int roleId)
        {
            return roles.TryGetValue(roleId, out var name) ? name : "Unknown";
        }
    }
}

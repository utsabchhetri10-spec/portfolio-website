using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;
using EduBridge_WAPP.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduBridge_WAPP.Controllers.Educator
{
    public class EducatorController : Controller
    {
        private readonly IEducatorService _svc;
        private readonly IWebHostEnvironment _env;
        public EducatorController(IEducatorService svc, IWebHostEnvironment env) { _svc = svc; _env = env; }

        private int? CurrentUserId() => HttpContext.Session.GetInt32("UserId");
        private IActionResult? RequireEducator()
        {
            if (HttpContext.Session.GetString("UserRole") != "Educator") return RedirectToAction("Login", "Auth");
            return null;
        }

        public IActionResult Dashboard()
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courses = _svc.GetMyCourses(uid);
            var courseIds = courses.Select(c => c.CourseId).ToList();
            var assignmentIds = _svc.GetAssignmentsByEducator(uid).Select(a => a.AssignmentId).ToList();
            var submissions = _svc.GetSubmissionsForAssignments(assignmentIds);
            var gradedIds = submissions.Select(s => s.AssignmentSubmissionId).Where(id => _svc.GetGradeBySubmissionId(id) != null).ToHashSet();
            var pending = submissions.Count(s => !gradedIds.Contains(s.AssignmentSubmissionId));
            var students = _svc.GetEnrolmentsForCourses(courseIds).Select(e => e.UserId).Distinct().Count();
            var vm = new EducatorDashboardViewModel
            {
                EducatorName = HttpContext.Session.GetString("UserName") ?? "Educator",
                CourseCount = courses.Count, PendingSubmissions = pending, TotalStudents = students,
                RecentCourses = courses.Take(5).ToList()
            };
            return View(vm);
        }

        public IActionResult MyCourses()
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            return View(_svc.GetMyCourses(CurrentUserId()!.Value));
        }

        public IActionResult CreateCourse() { var g = RequireEducator(); if (g != null) return g; return View(new CourseFormViewModel()); }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateCourse(CourseFormViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            if (!ModelState.IsValid) return View(model);
            _svc.CreateCourse(new Course { EducatorId = CurrentUserId()!.Value, Title = model.Title, Description = model.Description, Status = model.Status, CreatedAt = DateTime.Now });
            TempData["Success"] = "Course created.";
            return RedirectToAction(nameof(MyCourses));
        }

        public IActionResult EditCourse(int id)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var c = _svc.GetCourseById(id, CurrentUserId()!.Value);
            if (c == null) return NotFound();
            return View(new CourseFormViewModel { CourseId = c.CourseId, Title = c.Title, Description = c.Description, Status = c.Status });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditCourse(CourseFormViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            if (!ModelState.IsValid) return View(model);
            _svc.UpdateCourse(new Course { CourseId = model.CourseId, EducatorId = CurrentUserId()!.Value, Title = model.Title, Description = model.Description, Status = model.Status });
            TempData["Success"] = "Course updated.";
            return RedirectToAction(nameof(MyCourses));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteCourse(int id)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            _svc.DeleteCourse(id, CurrentUserId()!.Value);
            TempData["Success"] = "Course deleted.";
            return RedirectToAction(nameof(MyCourses));
        }

        public IActionResult CourseContentManagement(int? courseId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courses = _svc.GetMyCourses(uid);
            var selected = courseId ?? courses.FirstOrDefault()?.CourseId;
            ViewBag.Courses = courses; ViewBag.SelectedCourseId = selected;
            ViewBag.Materials = selected.HasValue ? _svc.GetMaterials(selected.Value) : new List<LearningMaterial>();
            ViewBag.Assignments = selected.HasValue ? _svc.GetAssignmentsByCourse(selected.Value) : new List<Assignment>();
            ViewBag.Quizzes = selected.HasValue ? _svc.GetQuizzesByEducator(uid).Where(q => q.CourseId == selected.Value).ToList() : new List<Quiz>();
            return View();
        }

        public IActionResult UploadMaterials(int? courseId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            ViewBag.Courses = _svc.GetMyCourses(CurrentUserId()!.Value);
            return View(new MaterialUploadViewModel { CourseId = courseId ?? 0 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UploadMaterials(MaterialUploadViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            if (model.File == null || model.File.Length == 0) ModelState.AddModelError(nameof(model.File), "Please select a file.");
            if (_svc.GetCourseById(model.CourseId, uid) == null) ModelState.AddModelError(nameof(model.CourseId), "Invalid course.");
            if (!ModelState.IsValid) { ViewBag.Courses = _svc.GetMyCourses(uid); return View(model); }

            var uploads = Path.Combine(_env.WebRootPath, "uploads", "materials");
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.File!.FileName)}";
            using (var stream = new FileStream(Path.Combine(uploads, fileName), FileMode.Create)) { model.File.CopyTo(stream); }
            _svc.AddMaterial(new LearningMaterial { CourseId = model.CourseId, Title = model.Title, Description = model.Description, FilePath = $"/uploads/materials/{fileName}", UploadedAt = DateTime.Now });
            TempData["Success"] = "Material uploaded.";
            return RedirectToAction(nameof(CourseContentManagement), new { courseId = model.CourseId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteMaterial(int id, int courseId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            _svc.DeleteMaterial(id, CurrentUserId()!.Value);
            TempData["Success"] = "Material deleted.";
            return RedirectToAction(nameof(CourseContentManagement), new { courseId });
        }

        public IActionResult AssignmentManagement(int? courseId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            ViewBag.Courses = _svc.GetMyCourses(uid);
            ViewBag.Assignments = _svc.GetAssignmentsByEducator(uid);
            return View(new AssignmentFormViewModel { CourseId = courseId ?? 0 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AssignmentManagement(AssignmentFormViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            if (_svc.GetCourseById(model.CourseId, uid) == null) ModelState.AddModelError(nameof(model.CourseId), "Invalid course.");
            if (!ModelState.IsValid) { ViewBag.Courses = _svc.GetMyCourses(uid); ViewBag.Assignments = _svc.GetAssignmentsByEducator(uid); return View(model); }
            _svc.SaveAssignment(new Assignment { AssignmentId = model.AssignmentId, CourseId = model.CourseId, Title = model.Title, Description = model.Description, Deadline = model.Deadline, TotalMarks = model.TotalMarks, CreatedAt = DateTime.Now });
            TempData["Success"] = model.AssignmentId == 0 ? "Assignment created." : "Assignment updated.";
            return RedirectToAction(nameof(AssignmentManagement));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteAssignment(int id)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            _svc.DeleteAssignment(id, CurrentUserId()!.Value);
            TempData["Success"] = "Assignment deleted.";
            return RedirectToAction(nameof(AssignmentManagement));
        }

        public IActionResult QuizManagement(int? courseId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var quizzes = _svc.GetQuizzesByEducator(uid);
            ViewBag.Courses = _svc.GetMyCourses(uid);
            ViewBag.Quizzes = quizzes;
            ViewBag.Questions = _svc.GetQuestionsByQuizIds(quizzes.Select(q => q.QuizId));
            return View(new QuizFormViewModel { CourseId = courseId ?? 0 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult QuizManagement(QuizFormViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            if (_svc.GetCourseById(model.CourseId, uid) == null) ModelState.AddModelError(nameof(model.CourseId), "Invalid course.");
            if (!ModelState.IsValid) { var quizzes = _svc.GetQuizzesByEducator(uid); ViewBag.Courses = _svc.GetMyCourses(uid); ViewBag.Quizzes = quizzes; ViewBag.Questions = _svc.GetQuestionsByQuizIds(quizzes.Select(q => q.QuizId)); return View(model); }
            _svc.SaveQuiz(new Quiz { QuizId = model.QuizId, CourseId = model.CourseId, Title = model.Title, TimeLimitMinutes = model.TimeLimitMinutes, Deadline = model.Deadline, CreatedAt = DateTime.Now });
            TempData["Success"] = "Quiz saved.";
            return RedirectToAction(nameof(QuizManagement));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AddQuizQuestion(QuizQuestionFormViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            if (!ModelState.IsValid) { TempData["Error"] = "Invalid question data."; return RedirectToAction(nameof(QuizManagement)); }
            _svc.AddQuestion(new QuizQuestion { QuizId = model.QuizId, QuestionText = model.QuestionText, OptionA = model.OptionA, OptionB = model.OptionB, OptionC = model.OptionC, OptionD = model.OptionD, CorrectAnswer = model.CorrectAnswer, Marks = model.Marks });
            TempData["Success"] = "Question added.";
            return RedirectToAction(nameof(QuizManagement));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteQuiz(int id)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            _svc.DeleteQuiz(id, CurrentUserId()!.Value);
            TempData["Success"] = "Quiz deleted.";
            return RedirectToAction(nameof(QuizManagement));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteQuestion(int id)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            _svc.DeleteQuestion(id, CurrentUserId()!.Value);
            TempData["Success"] = "Question deleted.";
            return RedirectToAction(nameof(QuizManagement));
        }

        public IActionResult StudentSubmissions(int? courseId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courses = _svc.GetMyCourses(uid);
            var courseIds = courseId.HasValue ? new List<int> { courseId.Value } : courses.Select(c => c.CourseId).ToList();
            var assignments = _svc.GetAssignmentsByEducator(uid).Where(a => courseIds.Contains(a.CourseId)).ToList();
            var subs = _svc.GetSubmissionsForAssignments(assignments.Select(a => a.AssignmentId));
            var users = _svc.GetUsersByIds(subs.Select(s => s.UserId)).ToDictionary(u => u.UserId, u => u.FullName);
            var items = subs.Select(s => {
                var a = assignments.First(x => x.AssignmentId == s.AssignmentId);
                var g = _svc.GetGradeBySubmissionId(s.AssignmentSubmissionId);
                return new SubmissionListItemVm { AssignmentSubmissionId = s.AssignmentSubmissionId, AssignmentTitle = a.Title, StudentName = users.TryGetValue(s.UserId, out var n) ? n : $"User {s.UserId}", SubmissionFile = s.SubmissionFile, SubmittedAt = s.SubmittedAt, Status = s.Status, MarksAwarded = g?.MarksAwarded, Feedback = g?.Feedback };
            }).ToList();
            ViewBag.Courses = courses; ViewBag.SelectedCourseId = courseId;
            return View(items);
        }

        public IActionResult GradingFeedback(int submissionId)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            var sub = _svc.GetSubmissionsForAssignments(_svc.GetAssignmentsByEducator(CurrentUserId()!.Value).Select(a => a.AssignmentId)).FirstOrDefault(s => s.AssignmentSubmissionId == submissionId);
            if (sub == null) return NotFound();
            var assignment = _svc.GetAssignmentById(sub.AssignmentId);
            var grade = _svc.GetGradeBySubmissionId(submissionId);
            var student = _svc.GetUsersByIds(new[] { sub.UserId }).FirstOrDefault();
            ViewBag.Submission = sub; ViewBag.Assignment = assignment; ViewBag.Student = student;
            return View(new GradeInputViewModel { AssignmentSubmissionId = sub.AssignmentSubmissionId, UserId = sub.UserId, AssignmentId = sub.AssignmentId, CourseId = assignment?.CourseId ?? 0, MarksAwarded = grade?.MarksAwarded ?? 0, Feedback = grade?.Feedback });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult GradingFeedback(GradeInputViewModel model)
        {
            var guard = RequireEducator(); if (guard != null) return guard;
            if (!ModelState.IsValid) return View(model);
            _svc.SaveGrade(new Grade { AssignmentSubmissionId = model.AssignmentSubmissionId, EducatorId = CurrentUserId()!.Value, MarksAwarded = model.MarksAwarded, Feedback = model.Feedback, GradedAt = DateTime.Now }, model.AssignmentSubmissionId);
            TempData["Success"] = "Grade saved.";
            return RedirectToAction(nameof(StudentSubmissions), new { courseId = model.CourseId });
        }
    }
}

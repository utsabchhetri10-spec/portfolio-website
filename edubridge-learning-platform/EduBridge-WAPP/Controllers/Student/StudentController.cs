using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;
using EduBridge_WAPP.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduBridge_WAPP.Controllers.Student
{
    public class StudentController : Controller
    {
        private readonly IStudentService _svc;
        private readonly IWebHostEnvironment _env;
        public StudentController(IStudentService svc, IWebHostEnvironment env) { _svc = svc; _env = env; }

        private int? CurrentUserId() => HttpContext.Session.GetInt32("UserId");
        private IActionResult? RequireStudent()
        {
            if (HttpContext.Session.GetString("UserRole") != "Student") return RedirectToAction("Login", "Auth");
            return null;
        }

        public IActionResult Dashboard()

        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var enrolments = _svc.GetMyEnrolments(uid);
            var courseIds = enrolments.Select(e => e.CourseId).ToList();
            var courses = courseIds.Select(id => _svc.GetCourseById(id)).Where(c => c != null).Cast<Course>().ToDictionary(c => c.CourseId);
            var vm = new StudentDashboardViewModel
            {
                StudentName = HttpContext.Session.GetString("UserName") ?? "Student",
                EnrolledCourses = enrolments.Select(e => new EnrolmentCourseVm
                {
                    EnrolmentId = e.EnrolmentId,
                    CourseId = e.CourseId,
                    CourseTitle = courses.TryGetValue(e.CourseId, out var c) ? c.Title : $"Course #{e.CourseId}",
                    Description = courses.TryGetValue(e.CourseId, out var c2) ? c2.Description : null,
                    EnrolmentDate = e.EnrolmentDate,
                    Status = e.IsActive ? "Active" : "Withdrawn"
                }).ToList(),
                UpcomingAssignments = _svc.GetAssignmentsForCourses(courseIds).Where(a => a.Deadline >= DateTime.Now.AddDays(-1)).Take(5).ToList(),
                RecentThreads = _svc.GetThreads(null).Where(t => courseIds.Contains(t.CourseId)).Take(5).ToList(),
                CourseTitles = _svc.GetCourseTitles(courseIds)
            };
            vm.AvailableQuizzes = _svc.GetQuizzesByCourseIds(courseIds).Take(5).ToList();
            return View(vm);
        }

        public IActionResult CourseBrowser(string? search)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courses = _svc.GetPublishedCourses(search, null);
            ViewBag.Search = search;
            ViewBag.EnrolledIds = _svc.GetMyEnrolments(uid).Select(e => e.CourseId).ToHashSet();
            return View(courses);
        }

        public IActionResult CourseDetails(int id)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var course = _svc.GetCourseById(id);
            if (course == null) return NotFound();
            var vm = new CourseDetailsViewModel { Course = course, IsEnrolled = _svc.IsEnrolled(uid, id), EnrolledCount = _svc.GetEnrolledCount(id) };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Enrol(int courseId)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            _svc.Enrol(CurrentUserId()!.Value, courseId);
            TempData["Success"] = "Enrolled successfully.";
            return RedirectToAction(nameof(MyCourses));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Withdraw(int enrolmentId)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            _svc.Withdraw(enrolmentId, CurrentUserId()!.Value);
            TempData["Success"] = "Course withdrawn.";
            return RedirectToAction(nameof(MyCourses));
        }

        public IActionResult MyCourses()
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var enrolments = _svc.GetMyEnrolments(uid);
            var courses = _svc.GetCourseTitles(enrolments.Select(e => e.CourseId));
            var vm = enrolments.Select(e => new EnrolmentCourseVm
            {
                EnrolmentId = e.EnrolmentId,
                CourseId = e.CourseId,
                CourseTitle = courses.TryGetValue(e.CourseId, out var t) ? t : $"Course #{e.CourseId}",
                EnrolmentDate = e.EnrolmentDate,
                Status = e.IsActive ? "Active" : "Withdrawn"
            }).ToList();
            return View(vm);
        }

        public IActionResult LearningMaterials(int? courseId)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courseIds = _svc.GetMyEnrolments(uid).Select(e => e.CourseId).ToList();
            ViewBag.Courses = courseIds.Select(id => _svc.GetCourseById(id)).Where(c => c != null).Cast<Course>().ToList();
            ViewBag.SelectedCourseId = courseId;
            return View(_svc.GetMaterialsForCourses(courseIds, courseId));
        }

        public IActionResult Assignments()
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courseIds = _svc.GetMyEnrolments(uid).Select(e => e.CourseId).ToList();
            ViewBag.Courses = _svc.GetCourseTitles(courseIds);
            ViewBag.SubmittedIds = _svc.GetMySubmissions(uid).Select(s => s.AssignmentId).ToHashSet();
            return View(_svc.GetAssignmentsForCourses(courseIds));
        }

        public IActionResult AssignmentSubmission(int assignmentId)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var a = _svc.GetAssignmentById(assignmentId);
            if (a == null) return NotFound();
            return View(new AssignmentSubmissionInputModel { AssignmentId = a.AssignmentId, AssignmentTitle = a.Title, CourseId = a.CourseId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AssignmentSubmission(AssignmentSubmissionInputModel model)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var a = _svc.GetAssignmentById(model.AssignmentId);
            if (a == null) return NotFound();
            if (model.SubmissionFile == null || model.SubmissionFile.Length == 0)
                ModelState.AddModelError(nameof(model.SubmissionFile), "Please select a file to upload.");
            if (!ModelState.IsValid) { model.AssignmentTitle = a.Title; model.CourseId = a.CourseId; return View(model); }

            var uploads = Path.Combine(_env.WebRootPath, "uploads", "submissions");
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.SubmissionFile!.FileName)}";
            var fullPath = Path.Combine(uploads, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create)) { model.SubmissionFile.CopyTo(stream); }
            var relativePath = $"/uploads/submissions/{fileName}";
            _svc.SubmitAssignment(model.AssignmentId, CurrentUserId()!.Value, relativePath, model.Comments);
            TempData["Success"] = "Assignment submitted successfully.";
            return RedirectToAction(nameof(Assignments));
        }

        public IActionResult Quiz(int id)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var quiz = _svc.GetQuizById(id);
            if (quiz == null) return NotFound();
            var vm = new QuizAttemptInputModel { QuizId = quiz.QuizId, QuizTitle = quiz.Title, TimeLimitMinutes = quiz.TimeLimitMinutes, Questions = _svc.GetQuizQuestions(id) };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Quiz(QuizAttemptInputModel model)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var questions = _svc.GetQuizQuestions(model.QuizId);
            int score = 0, total = 0;
            foreach (var q in questions)
            {
                total += q.Marks;
                if (model.Answers.TryGetValue(q.QuizQuestionId, out var ans) && string.Equals(ans, q.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                    score += q.Marks;
            }
            _svc.SaveQuizAttempt(new QuizAttempt { QuizId = model.QuizId, UserId = CurrentUserId()!.Value, Score = score, TotalMarks = total, AttemptedAt = DateTime.Now });
            TempData["Success"] = $"Quiz submitted. Score: {score}/{total}.";
            return RedirectToAction(nameof(GradesResults));
        }

        public IActionResult GradesResults()
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var submissions = _svc.GetMySubmissions(uid);
            var subIds = submissions.Select(s => s.AssignmentSubmissionId).ToList();
            var grades = _svc.GetGradesForSubmissions(subIds);
            var assignments = _svc.GetAssignmentsForCourses(_svc.GetMyEnrolments(uid).Select(e => e.CourseId));
            ViewBag.Assignments = assignments.ToDictionary(a => a.AssignmentId);
            ViewBag.Submissions = submissions;
            ViewBag.Attempts = _svc.GetMyQuizAttempts(uid);
            ViewBag.Quizzes = _svc.GetQuizzesByCourseIds(_svc.GetMyEnrolments(uid).Select(e => e.CourseId)).ToDictionary(q => q.QuizId);
            ViewBag.Courses = _svc.GetCourseTitles(_svc.GetMyEnrolments(uid).Select(e => e.CourseId));
            return View(grades);
        }
        public IActionResult Quizzes()
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var courseIds = _svc.GetMyEnrolments(uid).Select(e => e.CourseId).ToList();
            var quizzes = _svc.GetQuizzesByCourseIds(courseIds).ToList(); // ← .ToList()
            ViewBag.CourseTitles = _svc.GetCourseTitles(courseIds);
            return View("Quizzes", quizzes);
        }
        public IActionResult DiscussionForum(int? courseId)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            var uid = CurrentUserId()!.Value;
            var myCourseIds = _svc.GetMyEnrolments(uid).Select(e => e.CourseId).ToList();
            ViewBag.Courses = myCourseIds.Select(id => _svc.GetCourseById(id)).Where(c => c != null).Cast<Course>().ToList();
            ViewBag.SelectedCourseId = courseId;
            var threads = _svc.GetThreads(courseId).Where(t => myCourseIds.Contains(t.CourseId)).ToList();
            ViewBag.Posts = _svc.GetPostsForThreads(threads.Select(t => t.DiscussionThreadId));
            var userIds = threads.Select(t => t.UserId).Concat(ViewBag.Posts is List<DiscussionPost> p ? p.Select(x => x.UserId) : Enumerable.Empty<int>());
            ViewBag.UserNames = _svc.GetUserNames(userIds.Distinct());
            return View(threads);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateThread(DiscussionInputModel model)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            if (!ModelState.IsValid) { TempData["Error"] = "Please provide a valid title and message."; return RedirectToAction(nameof(DiscussionForum), new { courseId = model.CourseId }); }
            _svc.CreateThread(new DiscussionThread { CourseId = model.CourseId, UserId = CurrentUserId()!.Value, Title = model.Title, Body = model.Body, CreatedAt = DateTime.Now, IsActive = true });
            TempData["Success"] = "Thread created.";
            return RedirectToAction(nameof(DiscussionForum), new { courseId = model.CourseId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ReplyThread(DiscussionReplyInputModel model)
        {
            var guard = RequireStudent(); if (guard != null) return guard;
            if (!ModelState.IsValid) { TempData["Error"] = "Reply message is required."; return RedirectToAction(nameof(DiscussionForum)); }
            _svc.CreatePost(new DiscussionPost { DiscussionThreadId = model.DiscussionThreadId, UserId = CurrentUserId()!.Value, Body = model.Body, CreatedAt = DateTime.Now });
            TempData["Success"] = "Reply posted.";
            return RedirectToAction(nameof(DiscussionForum));
        }
    }
}

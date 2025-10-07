using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quiz_platfrom.Data;
using Quiz_platfrom.Models;
using Quiz_platfrom.ViewModels;
using System.Text.Json;

namespace Quiz_platfrom.Controllers {
    //[Authorize] // user must be logged in
    public class QuizController : Controller {
        private readonly ApplicationDbContext _db;
        public QuizController(ApplicationDbContext db) {
            _db = db;
        }


        // Landing page after login/register
        public IActionResult Index(string? topic) {
            // Get distinct topics
            var topics = _db.Questions.Select(q => q.Topic).Distinct().ToList();

            // Get filtered questions
            var questions = _db.Questions
                .Where(q => string.IsNullOrEmpty(topic) || q.Topic == topic)
                .ToList();

            ViewBag.Topics = topics;
            ViewBag.SelectedTopic = topic;

            return View(questions);
        }

        [HttpGet]
        public async Task<IActionResult> StartQuiz(string topic) {
            if (topic == null) return View("Warning_select_a_topic");
            if (string.IsNullOrEmpty(topic)) return BadRequest();

            // choose questions for the attempt; you can change selection logic (all, random N, etc.)
            var questions = await _db.Questions.Where(q => q.Topic == topic).ToListAsync();
            if (!questions.Any()) return RedirectToAction("Index", "Quiz"); // or show message

            // Option: shuffle and take first N
            var rnd = new Random();
            var selected = questions.OrderBy(x => rnd.Next()).ToList(); // or .Take(N)

            // ===== Replace UserManager usage with session-based lookup =====
            // Try to get user by email from session
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) {
                // not logged in — redirect to login
                return RedirectToAction("Login", "Account");
            }

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null) {
                // session had stale data or user deleted — clear session and ask to login again
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }
            // =============================================================

            var attempt = new QuizAttempt
            {
                UserId = user.Id, // assumes QuizAttempt.UserId is int (or adjust if GUID/string)
                Topic = topic,
                QuestionIdsJson = JsonSerializer.Serialize(selected.Select(q => q.Id).ToList()),
                StartUtc = DateTime.UtcNow,
                DurationMinutes = 10,
                TotalQuestions = selected.Count,
                TimedOut = false
            };

            _db.QuizAttempts.Add(attempt);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(TakeQuiz), new { attemptId = attempt.Id });
        }

        [HttpGet]
        public IActionResult TakeQuiz(int attemptId) {
            var attempt = _db.QuizAttempts.Find(attemptId);
            if (attempt == null) return NotFound();

            if (attempt.CompletedUtc != null) {
                // already completed — redirect to result
                return RedirectToAction(nameof(Result), new { attemptId });
            }

            // load questions
            var qIds = JsonSerializer.Deserialize<List<int>>(attempt.QuestionIdsJson);
            var questions = _db.Questions
                            .Where(q => qIds.Contains(q.Id))
                            .ToList() // ← bring it into memory first
                            .OrderBy(q => qIds.IndexOf(q.Id)) // now safe
                            .ToList();

            var model = new TakeQuizViewModel
            {
                AttemptId = attempt.Id,
                DurationSeconds = attempt.DurationMinutes * 60,
                StartUtc = attempt.StartUtc,
                Questions = questions
            };

            return View(model); // will render the page with timer
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuiz(int attemptId, Dictionary<int, string> answers) // answers: questionId -> "A"/"B"/...
    {
            var attempt = await _db.QuizAttempts.FindAsync(attemptId);
            if (attempt == null) return NotFound();

            // Server-side time check
            var now = DateTime.UtcNow;
            var deadline = attempt.StartUtc.AddMinutes(attempt.DurationMinutes);
            bool timedOut = now > deadline;
            attempt.TimedOut = timedOut;

            // load questions
            var qIds = JsonSerializer.Deserialize<List<int>>(attempt.QuestionIdsJson);
            var questions = _db.Questions.Where(q => qIds.Contains(q.Id)).ToList();

            int correct = 0;
            foreach (var q in questions) {
                if (answers != null && answers.TryGetValue(q.Id, out var selected)) {
                    if (!string.IsNullOrEmpty(selected)) {
                        char selChar = char.ToUpper(selected[0]); // fixed line
                        if (char.ToString(selChar) == q.CorrectOption)
                            correct++;
                    }
                }
                // if no answer or invalid, it's wrong
            }

            attempt.Score = correct;
            attempt.CompletedUtc = now;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Result), new { attemptId = attempt.Id });
        }


        [HttpGet]
        public IActionResult Result() {
            //int attemptId
            //var attempt = _db.QuizAttempts.Find(attemptId);
            //if (attempt == null) return NotFound();

            //var qIds = JsonSerializer.Deserialize<List<int>>(attempt.QuestionIdsJson);
            //var questions = _db.Questions.Where(q => qIds.Contains(q.Id)).ToList();

            //var vm = new ResultViewModel
            //{
            //    Attempt = attempt,
            //    Questions = questions
            //};
            return View();
        }
        // Start quiz for selected topic
        public IActionResult Start(string topic) {
            var questions = _db.Questions
                .Where(q => q.Topic == topic)
                .ToList();

            return View(questions); // Show quiz UI
        }

    }
}

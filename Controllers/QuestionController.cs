using Microsoft.AspNetCore.Mvc;
using Quiz_platfrom.Data;
using Quiz_platfrom.Models;

namespace Quiz_platfrom.Controllers {
    public class QuestionController : Controller {
        private readonly ApplicationDbContext _db;
        public QuestionController(ApplicationDbContext db) {
            _db = db;
        }
        [HttpGet]
        public IActionResult ShowQuestions() {
            var quesObj = _db.Questions.ToList();
            return View(quesObj);
        }
        public IActionResult AddQuestion() {
            return View();
        }
        // GET: QuestionController/Create
        [HttpPost]
        public IActionResult saveQuestion(Question quesObj) {
            if (quesObj == null) return NotFound();
            _db.Questions.Add(quesObj);
            _db.SaveChanges();
            TempData["success"] = "Created Successfully";
            return RedirectToAction("ShowQuestions");
        }

        // GET: QuestionController/Edit/5
        [HttpGet]
        public ActionResult Edit(int id) {
            if (id == 0) return NotFound();
            Question? quesObj = _db.Questions.FirstOrDefault(x => x.Id == id);
            if (quesObj == null) return NotFound();
            return View(quesObj);
        }

        // POST: QuestionController/Edit/5
        [HttpPost]
        public IActionResult EditPost(Question tobeUpdated) {
            if (tobeUpdated == null) return NotFound();
            _db.Questions.Update(tobeUpdated);
            _db.SaveChanges();
            return RedirectToAction("ShowQuestions");
        }

        // GET: QuestionController/Delete/5
        [HttpGet]
        public IActionResult DeleteQuestionPage(int? id) {
            if (id == 0 || id == null) return NotFound();
            Question? quesObj = _db.Questions.FirstOrDefault(x => x.Id == id);
            if (quesObj == null) return NotFound();
            return View(quesObj);
        }

        // POST: QuestionController/Delete/5
        [HttpPost]
        public IActionResult DeleteQuestion(int id) {
            var tobeDeleted = _db.Questions.FirstOrDefault(u => u.Id == id);
            if (tobeDeleted == null) return NotFound();
            _db.Questions.Remove(tobeDeleted);
            _db.SaveChanges();
            return RedirectToAction("ShowQuestions");
        }
        [HttpGet]
        [HttpGet]
        public IActionResult Filter(string? topic) {
            var questions = _db.Questions
                .Where(q => string.IsNullOrEmpty(topic) || q.Topic == topic)
                .OrderByDescending(q => q.Id)
                .ToList(); // <- List<Question>

            // Reuse your listing view (e.g., ShowQuestions.cshtml) that expects IEnumerable<Question>
            return View("ShowQuestions", questions); 
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SCD_QUIZ_2.Data;
using SCD_QUIZ_2.Models;

namespace SCD_QUIZ_2.Controllers
{
    public class StudentQuizController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentQuizController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StudentQuiz
        public async Task<IActionResult> Index()
        {
            return View(await _context.StudentQuizzes.ToListAsync());
        }

        // GET: StudentQuiz/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studentQuiz = await _context.StudentQuizzes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (studentQuiz == null)
            {
                return NotFound();
            }

            return View(studentQuiz);
        }

        // GET: StudentQuiz/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: StudentQuiz/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StudentName,QuizTitle,Score")] StudentQuiz studentQuiz)
        {
            if (ModelState.IsValid)
            {
                _context.Add(studentQuiz);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(studentQuiz);
        }

        // GET: StudentQuiz/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studentQuiz = await _context.StudentQuizzes.FindAsync(id);
            if (studentQuiz == null)
            {
                return NotFound();
            }
            return View(studentQuiz);
        }

        // POST: StudentQuiz/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentName,QuizTitle,Score")] StudentQuiz studentQuiz)
        {
            if (id != studentQuiz.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(studentQuiz);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentQuizExists(studentQuiz.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(studentQuiz);
        }

        // GET: StudentQuiz/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studentQuiz = await _context.StudentQuizzes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (studentQuiz == null)
            {
                return NotFound();
            }

            return View(studentQuiz);
        }

        // POST: StudentQuiz/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var studentQuiz = await _context.StudentQuizzes.FindAsync(id);
            if (studentQuiz != null)
            {
                _context.StudentQuizzes.Remove(studentQuiz);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentQuizExists(int id)
        {
            return _context.StudentQuizzes.Any(e => e.Id == id);
        }
        [Route("StudentQuiz/Attempt/{quizTitle}")]
        public IActionResult Attempt(string quizTitle)
        {
            if (string.IsNullOrEmpty(quizTitle))
                return BadRequest();

            var questions = _context.Questions
                .Where(q => q.QuizTitle == quizTitle)
                .ToList();

            if (questions.Count == 0)
                return Content($"No questions found for quiz: {quizTitle}");

            return View(questions);
        }


        [HttpPost]
        public IActionResult Submit(string studentName, string quizTitle, string[] answers)
        {
            var questions = _context.Questions
                .Where(q => q.QuizTitle == quizTitle)
                .ToList();

            int score = 0;

            for (int i = 0; i < questions.Count; i++)
            {
                if (answers.Length > i && answers[i] == questions[i].CorrectOption)
                    score++;
            }

            var result = new StudentQuiz
            {
                StudentName = studentName,
                QuizTitle = quizTitle,
                Score = score
            };

            _context.StudentQuizzes.Add(result);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}

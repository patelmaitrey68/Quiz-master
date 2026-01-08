using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly IQuestionsRepository _questionsRepository;
        private readonly IQuizRepository _quizRepository;

        public QuestionsController(IQuestionsRepository questionsRepository, IQuizRepository quizRepository)
        {
            _questionsRepository = questionsRepository;
            _quizRepository = quizRepository;
        }

        // GET: Questions
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                // Session is not set, so redirect to the login page or take appropriate action
                return RedirectToAction("Login", "Users");
            }
            if (HttpContext.Session.GetInt32("QuizId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            int? currentQuizId = (int)HttpContext.Session.GetInt32("QuizId");
            var questions = await _questionsRepository.GetByQuizIdAsync(currentQuizId.Value);
            return View(questions);
        }

        // GET: Questions/GetQuestions/1
        public async Task<IActionResult> GetQuestions(int? id)
        {
            int? currentQuizId = id;
            var questions = await _questionsRepository.GetByQuizIdAsync(currentQuizId.Value);
            return View(questions);
        }



        // GET: Questions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questions = await _questionsRepository.GetByIdAsync(id.Value);
            if (questions == null)
            {
                return NotFound();
            }

            return View(questions);
        }

        // GET: Questions/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                // Session is not set, so redirect to the login page or take appropriate action
                return RedirectToAction("Login", "Users");
            }
            if (HttpContext.Session.GetInt32("QuizId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Questions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("QuestionsId,QuestionsName,OptionA,OptionB,OptionC,OptionD,CorrectOption")] Questions questions)
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                // Session is not set, so redirect to the login page or take appropriate action
                return RedirectToAction("Login", "Users");
            }

            if (HttpContext.Session.GetInt32("QuizId") == null)
            {
                return RedirectToAction("Index", "Home");
            }

            string COption = questions.CorrectOption;
            switch (questions.CorrectOption)
            {
                case "A":
                    COption = questions.OptionA;
                    break;

                case "B":
                    COption = questions.OptionB;
                    break;

                case "C":
                    COption = questions.OptionC;
                    break;

                case "D":
                    COption = questions.OptionD;
                    break;
            }

            questions.CorrectOption = COption;
            questions.QuizId = (int)HttpContext.Session.GetInt32("QuizId");
            questions.Quiz = await _quizRepository.GetByIdAsync(questions.QuizId);
            Console.WriteLine("************");
            Console.WriteLine(questions.Quiz.Title);
            Console.WriteLine("************");

            if (ModelState.IsValid)
            {
                await _questionsRepository.AddAsync(questions);
                return RedirectToAction("Index", "Questions");
            }
            else
            {
                Console.WriteLine("Validation Errors:");
                foreach (var modelState in ModelState.Values)
                {
                    foreach (var error in modelState.Errors)
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                }
            }
            return View(questions);
        }

        // GET: Questions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questions = await _questionsRepository.GetByIdAsync(id.Value);
            if (questions == null)
            {
                return NotFound();
            }
            return View(questions);
        }

        // POST: Questions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,QuestionsName,OptionA,OptionB,OptionC,OptionD,CorrectOption")] Questions updatedQuestion)
        {
            if (id != updatedQuestion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Load the existing question from the database
                var existingQuestion = await _questionsRepository.GetByIdAsync(id);

                if (existingQuestion == null)
                {
                    return NotFound();
                }

                // Update the fields of the existing question with the values from the updatedQuestion
                existingQuestion.QuestionsName = updatedQuestion.QuestionsName;
                existingQuestion.OptionA = updatedQuestion.OptionA;
                existingQuestion.OptionB = updatedQuestion.OptionB;
                existingQuestion.OptionC = updatedQuestion.OptionC;
                existingQuestion.OptionD = updatedQuestion.OptionD;
                string COption = updatedQuestion.CorrectOption;
                switch (updatedQuestion.CorrectOption)
                {
                    case "A":
                        COption = updatedQuestion.OptionA;
                        break;

                    case "B":
                        COption = updatedQuestion.OptionB;
                        break;

                    case "C":
                        COption = updatedQuestion.OptionC;
                        break;

                    case "D":
                        COption = updatedQuestion.OptionD;
                        break;
                }

                existingQuestion.CorrectOption = COption;

                await _questionsRepository.UpdateAsync(existingQuestion);
                return RedirectToAction(nameof(Index));
            }
            return View(updatedQuestion);
        }


        // GET: Questions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questions = await _questionsRepository.GetByIdAsync(id.Value);
            if (questions == null)
            {
                return NotFound();
            }

            return View(questions);
        }

        // POST: Questions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var questions = await _questionsRepository.GetByIdAsync(id);
            if (questions != null)
            {
                await _questionsRepository.DeleteAsync(questions);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

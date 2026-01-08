using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Controllers
{
    public class QuizController : Controller
    {
        private readonly IQuizRepository _quizRepository;
        private readonly IQuestionsRepository _questionsRepository;
        private readonly IQuizQuestionRepository _quizQuestionRepository;
        private readonly IQuizUserHistoryRepository _quizUserHistoryRepository;
        private readonly IUsersRepository _usersRepository;

        public QuizController(
            IQuizRepository quizRepository,
            IQuestionsRepository questionsRepository,
            IQuizQuestionRepository quizQuestionRepository,
            IQuizUserHistoryRepository quizUserHistoryRepository,
            IUsersRepository usersRepository)
        {
            _quizRepository = quizRepository;
            _questionsRepository = questionsRepository;
            _quizQuestionRepository = quizQuestionRepository;
            _quizUserHistoryRepository = quizUserHistoryRepository;
            _usersRepository = usersRepository;
        }
        // GET: Quiz
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                return RedirectToAction("Login", "Users");
            }

            if (TempData.ContainsKey("QuizEvaluated") && (bool)TempData["QuizEvaluated"])
            {
                TempData.Remove("QuizEvaluated"); // Clear TempData
            }

            // Get all quizzes with their Questions loaded
            var quizzes = await _quizRepository.GetAllWithQuestionsAsync();

            // Filter quizzes with non-empty Questions list
            var quizzesWithQuestions = quizzes.Where(q => q.Questions.Any()).ToList();

            // Remove quizzes with empty Questions list
            var quizzesToRemove = quizzes.Except(quizzesWithQuestions).ToList();

            if (quizzesToRemove.Any())
            {
                // Remove quizzes with empty Questions lists from the database
                foreach (var q in quizzesToRemove)
                {
                    await _quizRepository.DeleteAsync(q);
                }
            }

            return View(quizzesWithQuestions);
        }


        public async Task<IActionResult> MyQuizes()
        {
            
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                return RedirectToAction("Login", "Users");
            }

            
            int userId = HttpContext.Session.GetInt32("Id") ?? 0;

            
            if (TempData.ContainsKey("QuizEvaluated") && (bool)TempData["QuizEvaluated"])
            {
                TempData.Remove("QuizEvaluated"); // Clear TempData
            }

            // Retrieve the list of quizzes associated with the userId
            var quizzes = await _quizRepository.GetByUserIdAsync(userId);
            foreach (var quiz in quizzes)
            {
                
            Console.WriteLine(quiz.UserId);
            }


            if (quizzes != null)
            {
                return View(quizzes);
            }
            else
            {
                return Problem("Entity set 'ApplicationDBContext.Quiz' is null.");
            }
        }



        // GET: Quiz/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quiz = await _quizRepository.GetByIdWithUserAsync(id.Value);
            Console.WriteLine("quiz.User");
            Console.WriteLine(quiz.User);
            if (quiz == null)
            {
                return NotFound();
            }

            return View(quiz);
        }

        [HttpPost, ActionName("Evaluate")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Evaluate(List<QuizQuestion> quizQuestions)
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                return RedirectToAction("Login", "Users");
            }
            if (TempData.ContainsKey("QuizEvaluated") && (bool)TempData["QuizEvaluated"])
            {
                return RedirectToAction("Index", "Home"); // Redirect to the home page


            }

            if (quizQuestions == null || !quizQuestions.Any())
            {
                return NotFound();
            }
            
            // Perform the evaluation here
            if (ModelState.IsValid)
            {
                int quizId = -1;
                // ModelState is valid, proceed with evaluation
                int correctAnswers = 0;
                foreach (var newQuestion in quizQuestions)
                {
                    var originalQuestion = await _quizQuestionRepository.GetByIdAsync(newQuestion.Id);
                    Console.WriteLine("newQuestion.Id");
                    Console.WriteLine(newQuestion.Id);

                    if (originalQuestion != null)
                    {
                        originalQuestion.SelectedOption = newQuestion.SelectedOption;
                        await _quizQuestionRepository.UpdateAsync(originalQuestion);
                        Console.WriteLine(originalQuestion.SelectedOption);

                        if (newQuestion.SelectedOption == originalQuestion.CorrectOption)
                        {
                            correctAnswers++;
                        }
                        quizId = originalQuestion.QuizId;
                    }
                    else
                    {
                        Console.WriteLine("not found asjb");
                    }
                }

                TempData["QuizEvaluated"] = true; // Set a flag

                TempData["CorrectAnswersCount"] = correctAnswers;

                int userId = (int)HttpContext.Session.GetInt32("Id");
                Console.WriteLine("userId");
                var user = await _usersRepository.GetByIdAsync(userId);
                
                Console.WriteLine(quizId);
                var quiz = await _quizRepository.GetByIdAsync(quizId);
                Console.WriteLine(quiz.Title);

                var quizUserHistory = new QuizUserHistory
                {
                    UserId = userId,
                    QuizId = quizId,
                    Score = correctAnswers,
                    DateTaken = DateTime.Now,
                    User = user,
                    Quiz = quiz
                };
                
                Console.WriteLine("Calculated");
                // Add the new QuizUserHistory entry to the database
                await _quizUserHistoryRepository.AddAsync(quizUserHistory);


                return View("EvaluationResult", quizQuestions);
            }
            else
            {
                // Log validation errors
                foreach (var key in ModelState.Keys)
                {
                    var modelStateEntry = ModelState[key];
                    foreach (var error in modelStateEntry.Errors)
                    {
                        var errorMessage = error.ErrorMessage;
                        Console.WriteLine($"Validation Error for {key}: {errorMessage}");
                    }
                }
                return View("Take", quizQuestions);
            }
        }


        public IActionResult EvaluationResult()
        {
            return View();
        }

        public async Task<IActionResult> Take(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (TempData.ContainsKey("QuizEvaluated") && (bool)TempData["QuizEvaluated"])
            {
                TempData.Remove("QuizEvaluated"); // Clear TempData

                return RedirectToAction("Index", "Home"); // Redirect to the home page
            }

            var questions = await _questionsRepository.GetByQuizIdAsync(id.Value);
            Console.WriteLine("Questions count: " + questions.Count);

            if (questions == null)
            {
                return NotFound();
            }

            // Create a list of QuizQuestion objects for the questions in the quiz
            var quizQuestions = questions.Select(q => new QuizQuestion
            {
                QuestionName = q.QuestionsName,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                SelectedOption = "",
                CorrectOption = q.CorrectOption,
                QuizId = (int)id
            }).ToList();
            Console.WriteLine(quizQuestions);

            // Store the list of QuizQuestion objects in the session
            //HttpContext.Session.Set<List<QuizQuestion>>("QuizQuestions", quizQuestions);
            foreach (var question in quizQuestions)
            {
                await _quizQuestionRepository.AddAsync(question);
            }
            return View(quizQuestions);
        }



        // GET: Quiz/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Quiz/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description")] Quiz quiz)
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                // Session is not set, so redirect to the login page or take appropriate action
                return RedirectToAction("Login", "Users");
            }

            var userId = (int)HttpContext.Session.GetInt32("Id");
            var user = await _usersRepository.GetByIdAsync(userId);

            quiz.User = user;
            
            quiz.Questions = null;
            if (ModelState.IsValid)
            {
                Console.WriteLine("Hii");
                await _quizRepository.AddAsync(quiz);
                Console.WriteLine(quiz.User.Name);
                // Store the created quiz's ID in the session
                HttpContext.Session.SetInt32("QuizId", quiz.Id);


                return RedirectToAction("Create", "Questions", null);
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

            Console.WriteLine("Hello");

            return View(quiz);
        }

        // GET: Quiz/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quiz = await _quizRepository.GetByIdAsync(id.Value);
            if (quiz == null)
            {
                return NotFound();
            }
            return View(quiz);
        }

        // POST: Quiz/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description")] Quiz quiz)
        {
            if (id != quiz.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Retrieve the existing quiz from the database and update only the Title and Description
                    var existingQuiz = await _quizRepository.GetByIdAsync(quiz.Id);
                    if (existingQuiz == null)
                    {
                        return NotFound();
                    }

                    existingQuiz.Title = quiz.Title;
                    existingQuiz.Description = quiz.Description;

                    await _quizRepository.UpdateAsync(existingQuiz);

                    return RedirectToAction(nameof(MyQuizes));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await QuizExists(quiz.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Handle other validation errors
            // ...

            return View(quiz);
        }



        // GET: Quiz/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quiz = await _quizRepository.GetByIdWithUserAsync(id.Value);
            if (quiz == null)
            {
                return NotFound();
            }

            return View(quiz);
        }

        // POST: Quiz/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var quiz = await _quizRepository.GetByIdAsync(id);
            if (quiz != null)
            {
                await _quizUserHistoryRepository.DeleteRangeByQuizIdAsync(id);
                await _quizRepository.DeleteAsync(quiz);
            }
            return RedirectToAction(nameof(MyQuizes));
        }

        private async Task<bool> QuizExists(int id)
        {
          return (await _quizRepository.GetByIdAsync(id)) != null;
        }
    }
}

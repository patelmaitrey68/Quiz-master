using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using Microsoft.AspNetCore.Http;
using QuizApplicationMVC.Repository.Interfaces;


namespace QuizApplicationMVC.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IQuizUserHistoryRepository _quizUserHistoryRepository;

        public UsersController(IUsersRepository usersRepository, IQuizUserHistoryRepository quizUserHistoryRepository)
        {
            _usersRepository = usersRepository;
            _quizUserHistoryRepository = quizUserHistoryRepository;
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home", null);
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = await _usersRepository.GetAllAsync();
            return View(users);
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var users = await _usersRepository.GetByIdAsync(id.Value);
            if (users == null)
            {
                return NotFound();
            }

            return View(users);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([Bind("Email,Password")] Users users)
        {

            Console.WriteLine("SuccessFully Logged In");

            var userData = await _usersRepository.GetByEmailAndPasswordAsync(users.Email, users.Password);

            if (userData == null)
            {
                ModelState.AddModelError("", "User not found. Please check your email and password.");
                return View();
            }
            HttpContext.Session.SetInt32("Id", userData.Id);
            //HttpContext.Session.SetBa("Id", userData.Id);
            Console.WriteLine(HttpContext.Session.GetInt32("Id"));

            return RedirectToAction("Index", "Home", null);
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Password")] Users users)
        {
            if (ModelState.IsValid)
            {
                await _usersRepository.AddAsync(users);
                return RedirectToAction("Login", "Users", null);
            }
            return View(users);
        }

        public async Task<IActionResult> QuizHistory()
        {
            if (HttpContext.Session.GetInt32("Id") == null)
            {
                return RedirectToAction("Login", "Users");
            }

            // Assuming you have a relationship between users and quizzes in your database
            var userId = HttpContext.Session.GetInt32("Id");

            var quizHistory = await _quizUserHistoryRepository.GetByUserIdWithQuizAsync(userId.Value);

            quizHistory.Reverse(); // Reverse the list

            return View(quizHistory);
        }


        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var users = await _usersRepository.GetByIdAsync(id.Value);
            if (users == null)
            {
                return NotFound();
            }
            return View(users);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Password")] Users users)
        {
            if (id != users.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _usersRepository.UpdateAsync(users);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await UsersExists(users.Id))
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
            return View(users);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var users = await _usersRepository.GetByIdAsync(id.Value);
            if (users == null)
            {
                return NotFound();
            }

            return View(users);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var users = await _usersRepository.GetByIdAsync(id);
            if (users != null)
            {
                await _usersRepository.DeleteAsync(users);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> UsersExists(int id)
        {
          return (await _usersRepository.GetByIdAsync(id)) != null;
        }
    }
}

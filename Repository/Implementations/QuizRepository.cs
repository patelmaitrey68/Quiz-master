using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Repository.Implementations
{
	public class QuizRepository : IQuizRepository
	{
		private readonly ApplicationDBContext _dbContext;

		public QuizRepository(ApplicationDBContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<List<Quiz>> GetAllWithQuestionsAsync()
		{
			return await _dbContext.Quiz.Include(q => q.Questions).ToListAsync();
		}

		public async Task<List<Quiz>> GetByUserIdAsync(int userId)
		{
			return await _dbContext.Quiz.Where(q => q.UserId == userId).ToListAsync();
		}

		public async Task<Quiz> GetByIdAsync(int id)
		{
			return await _dbContext.Quiz.FirstOrDefaultAsync(q => q.Id == id);
		}

		public async Task<Quiz> GetByIdWithUserAsync(int id)
		{
			return await _dbContext.Quiz.Include(q => q.User).FirstOrDefaultAsync(q => q.Id == id);
		}

		public async Task AddAsync(Quiz quiz)
		{
			await _dbContext.Quiz.AddAsync(quiz);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAsync(Quiz quiz)
		{
			_dbContext.Quiz.Update(quiz);
			await _dbContext.SaveChangesAsync();
		}

		public async Task DeleteAsync(Quiz quiz)
		{
			_dbContext.Quiz.Remove(quiz);
			await _dbContext.SaveChangesAsync();
		}
	}
}



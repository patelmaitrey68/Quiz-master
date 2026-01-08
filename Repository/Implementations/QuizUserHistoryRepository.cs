using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Repository.Implementations
{
	public class QuizUserHistoryRepository : IQuizUserHistoryRepository
	{
		private readonly ApplicationDBContext _dbContext;

		public QuizUserHistoryRepository(ApplicationDBContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<List<QuizUserHistory>> GetByUserIdWithQuizAsync(int userId)
		{
			return await _dbContext.QuizUserHistory
				.Include(qu => qu.Quiz)
				.ThenInclude(q => q.Questions)
				.Where(qu => qu.UserId == userId)
				.ToListAsync();
		}

		public async Task AddAsync(QuizUserHistory history)
		{
			await _dbContext.QuizUserHistory.AddAsync(history);
			await _dbContext.SaveChangesAsync();
		}

		public async Task DeleteRangeByQuizIdAsync(int quizId)
		{
			var toRemove = _dbContext.QuizUserHistory.Where(qu => qu.QuizId == quizId);
			_dbContext.QuizUserHistory.RemoveRange(toRemove);
			await _dbContext.SaveChangesAsync();
		}
	}
}



using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Repository.Implementations
{
	public class QuizQuestionRepository : IQuizQuestionRepository
	{
		private readonly ApplicationDBContext _dbContext;

		public QuizQuestionRepository(ApplicationDBContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<QuizQuestion> GetByIdAsync(int id)
		{
			return await _dbContext.QuizQuestion.FirstOrDefaultAsync(q => q.Id == id);
		}

		public async Task AddRangeAsync(IEnumerable<QuizQuestion> quizQuestions)
		{
			await _dbContext.QuizQuestion.AddRangeAsync(quizQuestions);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAsync(QuizQuestion quizQuestion)
		{
			_dbContext.QuizQuestion.Update(quizQuestion);
			await _dbContext.SaveChangesAsync();
		}

		public async Task AddAsync(QuizQuestion quizQuestion)
		{
			await _dbContext.QuizQuestion.AddAsync(quizQuestion);
			await _dbContext.SaveChangesAsync();
		}
	}
}



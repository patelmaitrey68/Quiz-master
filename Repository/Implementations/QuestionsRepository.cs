using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Repository.Implementations
{
	public class QuestionsRepository : IQuestionsRepository
	{
		private readonly ApplicationDBContext _dbContext;

		public QuestionsRepository(ApplicationDBContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<List<Questions>> GetByQuizIdAsync(int quizId)
		{
			return await _dbContext.Questions
				.Where(q => q.QuizId == quizId)
				.ToListAsync();
		}

		public async Task<Questions> GetByIdAsync(int id)
		{
			return await _dbContext.Questions.FirstOrDefaultAsync(q => q.Id == id);
		}

		public async Task AddAsync(Questions question)
		{
			await _dbContext.Questions.AddAsync(question);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAsync(Questions question)
		{
			_dbContext.Questions.Update(question);
			await _dbContext.SaveChangesAsync();
		}

		public async Task DeleteAsync(Questions question)
		{
			_dbContext.Questions.Remove(question);
			await _dbContext.SaveChangesAsync();
		}
	}
}



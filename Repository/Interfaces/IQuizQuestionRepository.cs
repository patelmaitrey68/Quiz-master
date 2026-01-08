using System.Collections.Generic;
using System.Threading.Tasks;
using QuizApplicationMVC.Models;

namespace QuizApplicationMVC.Repository.Interfaces
{
	public interface IQuizQuestionRepository
	{
		Task<QuizQuestion> GetByIdAsync(int id);
		Task AddRangeAsync(IEnumerable<QuizQuestion> quizQuestions);
		Task UpdateAsync(QuizQuestion quizQuestion);
		Task AddAsync(QuizQuestion quizQuestion);
	}
}



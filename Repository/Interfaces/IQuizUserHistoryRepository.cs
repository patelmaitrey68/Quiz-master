using System.Collections.Generic;
using System.Threading.Tasks;
using QuizApplicationMVC.Models;

namespace QuizApplicationMVC.Repository.Interfaces
{
	public interface IQuizUserHistoryRepository
	{
		Task<List<QuizUserHistory>> GetByUserIdWithQuizAsync(int userId);
		Task AddAsync(QuizUserHistory history);
		Task DeleteRangeByQuizIdAsync(int quizId);
	}
}



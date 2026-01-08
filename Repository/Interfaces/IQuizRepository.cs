using System.Collections.Generic;
using System.Threading.Tasks;
using QuizApplicationMVC.Models;

namespace QuizApplicationMVC.Repository.Interfaces
{
	public interface IQuizRepository
	{
		Task<List<Quiz>> GetAllWithQuestionsAsync();
		Task<List<Quiz>> GetByUserIdAsync(int userId);
		Task<Quiz> GetByIdAsync(int id);
		Task<Quiz> GetByIdWithUserAsync(int id);
		Task AddAsync(Quiz quiz);
		Task UpdateAsync(Quiz quiz);
		Task DeleteAsync(Quiz quiz);
	}
}



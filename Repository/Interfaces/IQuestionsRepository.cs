using System.Collections.Generic;
using System.Threading.Tasks;
using QuizApplicationMVC.Models;

namespace QuizApplicationMVC.Repository.Interfaces
{
	public interface IQuestionsRepository
	{
		Task<List<Questions>> GetByQuizIdAsync(int quizId);
		Task<Questions> GetByIdAsync(int id);
		Task AddAsync(Questions question);
		Task UpdateAsync(Questions question);
		Task DeleteAsync(Questions question);
	}
}



using System.Collections.Generic;
using System.Threading.Tasks;
using QuizApplicationMVC.Models;

namespace QuizApplicationMVC.Repository.Interfaces
{
	public interface IUsersRepository
	{
		Task<List<Users>> GetAllAsync();
		Task<Users> GetByIdAsync(int id);
		Task<Users> GetByEmailAndPasswordAsync(string email, string password);
		Task AddAsync(Users user);
		Task UpdateAsync(Users user);
		Task DeleteAsync(Users user);
	}
}



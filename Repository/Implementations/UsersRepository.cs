using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuizApplicationMVC.Data;
using QuizApplicationMVC.Models;
using QuizApplicationMVC.Repository.Interfaces;

namespace QuizApplicationMVC.Repository.Implementations
{
	public class UsersRepository : IUsersRepository
	{
		private readonly ApplicationDBContext _dbContext;

		public UsersRepository(ApplicationDBContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<List<Users>> GetAllAsync()
		{
			return await _dbContext.Users.ToListAsync();
		}

		public async Task<Users> GetByIdAsync(int id)
		{
			return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
		}

		public async Task<Users> GetByEmailAndPasswordAsync(string email, string password)
		{
			return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
		}

		public async Task AddAsync(Users user)
		{
			await _dbContext.Users.AddAsync(user);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAsync(Users user)
		{
			_dbContext.Users.Update(user);
			await _dbContext.SaveChangesAsync();
		}

		public async Task DeleteAsync(Users user)
		{
			_dbContext.Users.Remove(user);
			await _dbContext.SaveChangesAsync();
		}
	}
}



using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HouseholdExpenses.Data.Repositories
{
	public class CategoryRepository
	{
		private readonly AppDbContext _context;

		public CategoryRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Category>> GetAllAsync()
		{
			return await _context.Categories
				.OrderBy(c => c.Name)
				.ToListAsync();
		}

		public async Task<Category?> GetByIdAsync(int id)
		{
			return await _context.Categories
				.FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task<Category?> GetByNameAsync(string name)
		{
			string nameKey = name.Trim().ToUpperInvariant();

			return await _context.Categories
				.FirstOrDefaultAsync(c =>
					EF.Property<string>(c, "NameKey") == nameKey);
		}

		public async Task AddAsync(Category category)
		{
			await _context.Categories.AddAsync(category);
		}
	}
}
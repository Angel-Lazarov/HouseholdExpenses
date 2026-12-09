
using HouseholdExpenses.Models;
using HouseholdExpenses.Data;
using Microsoft.EntityFrameworkCore;

namespace HouseholdExpenses.Data.Repositories
{
	public class ProductRepository
	{
		private readonly AppDbContext _context;

		public ProductRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Product>> GetAllAsync()
		{
			return await _context.Products
				.Include(p => p.Category)
				.OrderBy(p => p.Name)
				.ToListAsync();
		}

		public async Task<Product?> GetByNameAsync(string name)
		{
			string nameKey = name.Trim().ToUpperInvariant();

			return await _context.Products
				.Include(p => p.Category)
				.FirstOrDefaultAsync(
					p => EF.Property<string>(p, "NameKey") == nameKey);
		}

		public async Task<Product?> GetByIdAsync(int id)
		{
			return await _context.Products
				.Include(p => p.Category)
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task AddAsync(Product product)
		{
			await _context.Products.AddAsync(product);
		}

		public async Task<bool> HasExpensesAsync(int productId)
		{
			return await _context.Expenses
				.AnyAsync(e => e.ProductId == productId);
		}

		public async Task DeleteAsync(int id)
		{
			Product? product = await _context.Products
				.FirstOrDefaultAsync(p => p.Id == id);

			if (product != null)
				_context.Products.Remove(product);
		}
	}
}

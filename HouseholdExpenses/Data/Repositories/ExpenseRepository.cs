
using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HouseholdExpenses.Data.Repositories
{
	public class ExpenseRepository
	{
		private readonly AppDbContext _context;

		public ExpenseRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Expense>> GetAllAsync()
		{
			return await _context.Expenses
				.Include(e => e.Product)
					.ThenInclude(p => p.Category)
				.OrderByDescending(e => e.PurchaseDate)
				.ToListAsync();
		}

		public async Task<List<Expense>> GetByMonthAsync(int year, int month)
		{
			var startDate = new DateOnly(year, month, 1);
			var endDate = startDate.AddMonths(1);

			return await _context.Expenses
				.Include(e => e.Product)
					.ThenInclude(p => p.Category)
				.Where(e =>
					e.PurchaseDate >= startDate &&
					e.PurchaseDate < endDate)
				.OrderByDescending(e => e.PurchaseDate)
				.ToListAsync();
		}

		public async Task<Expense?> GetByIdAsync(int id)
		{
			return await _context.Expenses
				.Include(e => e.Product)
					.ThenInclude(p => p.Category)
				.FirstOrDefaultAsync(e => e.Id == id);
		}

		public async Task AddAsync(Expense expense)
		{
			await _context.Expenses.AddAsync(expense);
		}

		public void Update(Expense expense)
		{
			var entry = _context.Entry(expense);

			if (entry.State == EntityState.Detached)
			{
				_context.Expenses.Attach(expense);
			}

			entry.Property(e => e.ProductId).IsModified = true;
			entry.Property(e => e.PurchaseDate).IsModified = true;
			entry.Property(e => e.Price).IsModified = true;
			entry.Property(e => e.Quantity).IsModified = true;
		}

		public async Task DeleteAsync(int id)
		{
			var expense = await _context.Expenses
				.FirstOrDefaultAsync(e => e.Id == id);

			if (expense != null)
				_context.Expenses.Remove(expense);
		}
	}
}

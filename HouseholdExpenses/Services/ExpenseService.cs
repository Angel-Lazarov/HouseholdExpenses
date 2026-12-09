
using HouseholdExpenses.Data;
using HouseholdExpenses.Data.Repositories;
using HouseholdExpenses.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HouseholdExpenses.Services
{
	public class ExpenseService
	{
		private readonly ExpenseRepository _expenseRepository;
		private readonly UnitOfWork _unitOfWork;

		public ExpenseService(
			ExpenseRepository expenseRepository,
			UnitOfWork unitOfWork)
		{
			_expenseRepository = expenseRepository;
			_unitOfWork = unitOfWork;
		}

		public Task<List<Expense>> GetAllAsync()
		{
			return _expenseRepository.GetAllAsync();
		}

		public Task<List<Expense>> GetByMonthAsync(int year, int month)
		{
			return _expenseRepository.GetByMonthAsync(year, month);
		}

		public Task<Expense?> GetByIdAsync(int id)
		{
			return _expenseRepository.GetByIdAsync(id);
		}

		public async Task AddAsync(Expense expense)
		{
			await _expenseRepository.AddAsync(expense);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task UpdateAsync(Expense expense)
		{
			_expenseRepository.Update(expense);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			await _expenseRepository.DeleteAsync(id);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}

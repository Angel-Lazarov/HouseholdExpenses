using HouseholdExpenses.Data;
using HouseholdExpenses.Data.Repositories;
using HouseholdExpenses.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HouseholdExpenses.Services
{
	public class CategoryService
	{
		private readonly CategoryRepository _categoryRepository;
		private readonly UnitOfWork _unitOfWork;

		public CategoryService(CategoryRepository categoryRepository, UnitOfWork unitOfWork)
		{
			_categoryRepository = categoryRepository;
			_unitOfWork = unitOfWork;
		}
		public async Task<Category?> GetByNameAsync(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
				return null;

			return await _categoryRepository.GetByNameAsync(name);
		}

		public async Task<List<Category>> GetAllAsync()
		{
			return await _categoryRepository.GetAllAsync();
		}

		public async Task AddAsync(Category category)
		{
			if (string.IsNullOrWhiteSpace(category.Name))
				throw new ArgumentException("Името на категорията е задължително.");

			if (await _categoryRepository.GetByNameAsync(category.Name) != null)
				throw new InvalidOperationException("Тази категория вече съществува.");

			await _categoryRepository.AddAsync(category);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}

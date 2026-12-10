using HouseholdExpenses.Data;
using HouseholdExpenses.Data.Repositories;
using HouseholdExpenses.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HouseholdExpenses.Services
{
	public class CategoryService
	{
		private readonly CategoryRepository _categoryRepository;
		private readonly UnitOfWork _unitOfWork;

		public CategoryService(
			CategoryRepository categoryRepository,
			UnitOfWork unitOfWork)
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
				throw new ArgumentException(
					"Името на категорията е задължително.");

			category.Name = category.Name.Trim();

			if (await _categoryRepository.GetByNameAsync(category.Name) != null)
				throw new InvalidOperationException(
					"Тази категория вече съществува.");

			await _categoryRepository.AddAsync(category);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task UpdateAsync(int id, string newName)
		{
			if (string.IsNullOrWhiteSpace(newName))
				throw new ArgumentException(
					"Името на категорията е задължително.");

			newName = newName.Trim();

			Category? category =
				await _categoryRepository.GetByIdAsync(id);

			if (category == null)
				throw new InvalidOperationException(
					"Категорията не беше намерена.");

			Category? existingCategory =
				await _categoryRepository.GetByNameAsync(newName);

			if (existingCategory != null &&
				existingCategory.Id != id)
			{
				throw new InvalidOperationException(
					"Тази категория вече съществува.");
			}

			category.Name = newName;

			await _unitOfWork.SaveChangesAsync();
		}
	}
}
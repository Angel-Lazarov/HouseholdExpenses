
using HouseholdExpenses.Data;
using HouseholdExpenses.Data.Repositories;
using HouseholdExpenses.Models;

namespace HouseholdExpenses.Services
{
	public class ProductService
	{
		private readonly ProductRepository _productRepository;
		private readonly CategoryRepository _categoryRepository;
		private readonly UnitOfWork _unitOfWork;

		public ProductService(
			ProductRepository productRepository,
			CategoryRepository categoryRepository,
			UnitOfWork unitOfWork)
		{
			_productRepository = productRepository;
			_categoryRepository = categoryRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task<List<Product>> GetAllAsync()
		{
			return await _productRepository.GetAllAsync();
		}

		public async Task<Product?> GetByNameAsync(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
				return null;

			return await _productRepository.GetByNameAsync(name);
		}

		public async Task<Product?> GetByIdAsync(int id)
		{
			return await _productRepository.GetByIdAsync(id);
		}

		public async Task AddAsync(Product product, string categoryName)
		{
			ValidateProduct(product);

			Category category = await GetOrCreateCategoryAsync(categoryName);

			if (await _productRepository.GetByNameAsync(product.Name) != null)
				throw new InvalidOperationException(
					"Продукт с това име вече съществува.");

			product.Category = category;

			await _productRepository.AddAsync(product);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task UpdateAsync(
			int id,
			Product updatedProduct,
			string categoryName)
		{
			ValidateProduct(updatedProduct);

			Product? existingProduct =
				await _productRepository.GetByIdAsync(id);

			if (existingProduct == null)
				throw new InvalidOperationException(
					"Продуктът не съществува.");

			Product? duplicate =
				await _productRepository.GetByNameAsync(updatedProduct.Name);

			if (duplicate != null && duplicate.Id != id)
				throw new InvalidOperationException(
					"Продукт с това име вече съществува.");

			Category category = await GetOrCreateCategoryAsync(categoryName);

			existingProduct.Name = updatedProduct.Name.Trim();
			existingProduct.Category = category;
			existingProduct.ExpenseType = updatedProduct.ExpenseType;
			existingProduct.PricingType = updatedProduct.PricingType;

			await _unitOfWork.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			Product? product =
				await _productRepository.GetByIdAsync(id);

			if (product == null)
				throw new InvalidOperationException(
					"Продуктът не съществува.");

			if (await _productRepository.HasExpensesAsync(id))
				throw new InvalidOperationException(
					"Този продукт не може да бъде изтрит, защото вече участва в един или повече разходи.");

			await _productRepository.DeleteAsync(id);
			await _unitOfWork.SaveChangesAsync();
		}

		private async Task<Category> GetOrCreateCategoryAsync(
			string categoryName)
		{
			if (string.IsNullOrWhiteSpace(categoryName))
				throw new ArgumentException(
					"Името на категорията е задължително.");

			Category? category =
				await _categoryRepository.GetByNameAsync(categoryName);

			if (category != null)
				return category;

			category = new Category
			{
				Name = categoryName.Trim()
			};

			await _categoryRepository.AddAsync(category);

			return category;
		}

		private static void ValidateProduct(Product product)
		{
			if (string.IsNullOrWhiteSpace(product.Name))
				throw new ArgumentException(
					"Името на продукта е задължително.");

			if (product.Name.Trim().Length > 100)
				throw new ArgumentException(
					"Името на продукта не може да бъде по-дълго от 100 символа.");
		}
	}
}

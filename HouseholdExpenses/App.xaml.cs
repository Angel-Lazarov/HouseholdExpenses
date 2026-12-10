
using HouseholdExpenses.Data;
using HouseholdExpenses.Data.Repositories;
using HouseholdExpenses.Services;
using HouseholdExpenses.ViewModels;
using HouseholdExpenses.Views;
using HouseholdExpenses.Views.Pages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Windows;

namespace HouseholdExpenses
{
	public partial class App : Application
	{
		private ServiceProvider _serviceProvider = null!;
		private IServiceScope _scope = null!;

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			var services = new ServiceCollection();

			string dbPath = Path.Combine(
				AppDomain.CurrentDomain.BaseDirectory,
				"HouseholdExpenses.db");

			services.AddDbContext<AppDbContext>(options =>
				options.UseSqlite($"Data Source={dbPath}"));

			services.AddScoped<UnitOfWork>();

			services.AddScoped<CategoryRepository>();
			services.AddScoped<ProductRepository>();
			services.AddScoped<ExpenseRepository>();

			services.AddScoped<CategoryService>();
			services.AddScoped<ProductService>();
			services.AddScoped<ExpenseService>();

			// Навигацията използва същия Scope като страниците.
			services.AddScoped<NavigationService>();

			services.AddScoped<MainViewModel>();

			services.AddScoped<HomeViewModel>();
			services.AddScoped<HomePage>();

			services.AddScoped<ExpensesViewModel>();
			services.AddScoped<ExpensesPage>();

			services.AddScoped<ProductsViewModel>();
			services.AddScoped<ProductsPage>();

			services.AddScoped<CategoriesViewModel>();
			services.AddScoped<CategoriesPage>();

			services.AddScoped<ReportsViewModel>();
			services.AddScoped<ReportsPage>();

			services.AddTransient<AddExpenseViewModel>();
			services.AddTransient<AddExpenseWindow>();

			services.AddTransient<AddProductViewModel>();
			services.AddTransient<AddProductWindow>();

			services.AddTransient<AddCategoryViewModel>();
			services.AddTransient<AddCategoryWindow>();

			services.AddScoped<MainWindow>();

			_serviceProvider = services.BuildServiceProvider();

			// Един общ Scope за основния прозорец,
			// навигацията, страниците и техните услуги.
			_scope = _serviceProvider.CreateScope();

			var dbContext = _scope.ServiceProvider
				.GetRequiredService<AppDbContext>();

			dbContext.Database.Migrate();

			var navigationService = _scope.ServiceProvider
				.GetRequiredService<NavigationService>();

			var homePage = _scope.ServiceProvider
				.GetRequiredService<HomePage>();

			navigationService.CurrentPage = homePage;

			var mainWindow = _scope.ServiceProvider
				.GetRequiredService<MainWindow>();

			mainWindow.Show();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			_scope?.Dispose();
			_serviceProvider?.Dispose();

			base.OnExit(e);
		}
	}
}

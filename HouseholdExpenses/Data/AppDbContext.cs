using HouseholdExpenses.Data.Helpers;
using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseholdExpenses.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options)
			: base(options)
		{

		}

		public DbSet<Category> Categories { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<Expense> Expenses { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.ApplyConfigurationsFromAssembly(
				typeof(AppDbContext).Assembly);
		}

		public override int SaveChanges(bool acceptAllChangesOnSuccess)
		{
			EntityNameNormalizer.Normalize(this);

			return base.SaveChanges(acceptAllChangesOnSuccess);
		}

		public override Task<int> SaveChangesAsync(
			bool acceptAllChangesOnSuccess,
			CancellationToken cancellationToken = default)
		{
			EntityNameNormalizer.Normalize(this);

			return base.SaveChangesAsync(
				acceptAllChangesOnSuccess,
				cancellationToken);
		}
	}

}

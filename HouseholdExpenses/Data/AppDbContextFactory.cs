
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace HouseholdExpenses.Data
{
	public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
	{
		public AppDbContext CreateDbContext(string[] args)
		{
			string databasePath = Path.Combine(
				AppContext.BaseDirectory,
				"HouseholdExpenses.db");

			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseSqlite($"Data Source={databasePath}")
				.Options;

			return new AppDbContext(options);
		}
	}
}

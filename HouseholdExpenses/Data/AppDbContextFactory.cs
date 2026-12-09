using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HouseholdExpenses.Data
{
	public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
	{
		public AppDbContext CreateDbContext(string[] args)
		{
			string applicationDirectory =
				Path.GetDirectoryName(typeof(AppDbContextFactory).Assembly.Location)!;

			string databasePath =
				Path.Combine(applicationDirectory, "HouseholdExpenses.db");

			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseSqlite($"Data Source={databasePath}")
				.Options;

			return new AppDbContext(options);
		}
	}
}

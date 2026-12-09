using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseholdExpenses.Data.Helpers
{
	public static class EntityNameNormalizer
	{
		public static void Normalize(DbContext context)
		{
			foreach (var entry in context.ChangeTracker.Entries<Category>())
			{
				if (entry.State == EntityState.Added ||
					entry.State == EntityState.Modified)
				{
					entry.Entity.Name = entry.Entity.Name?.Trim() ?? string.Empty;

					entry.Property<string>("NameKey").CurrentValue =
						entry.Entity.Name.ToUpperInvariant();
				}
			}

			foreach (var entry in context.ChangeTracker.Entries<Product>())
			{
				if (entry.State == EntityState.Added ||
					entry.State == EntityState.Modified)
				{
					entry.Entity.Name = entry.Entity.Name?.Trim() ?? string.Empty;

					entry.Property<string>("NameKey").CurrentValue =
						entry.Entity.Name.ToUpperInvariant();
				}
			}
		}
	}
}

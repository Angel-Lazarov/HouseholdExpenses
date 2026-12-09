using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HouseholdExpenses.Data.Configurations
{
	public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
	{
		public void Configure(EntityTypeBuilder<Expense> builder)
		{
			builder.Property(e => e.Price)
				.IsRequired();

			builder.Property(e => e.Quantity)
				.IsRequired();

			builder.ToTable(t =>
			{
				t.HasCheckConstraint(
					"CK_Expenses_Quantity_Positive",
					"\"Quantity\" >= 1");
			});

			builder.HasOne(e => e.Product)
				.WithMany()
				.HasForeignKey(e => e.ProductId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}

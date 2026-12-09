using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HouseholdExpenses.Data.Configurations
{
	public class CategoryConfiguration : IEntityTypeConfiguration<Category>
	{
		public void Configure(EntityTypeBuilder<Category> builder)
		{
			builder.Property(c => c.Name)
				.IsRequired()
				.HasMaxLength(100);

			builder.Property<string>("NameKey")
				.IsRequired()
				.HasMaxLength(100);

			builder.HasIndex("NameKey")
				.IsUnique();

			builder.ToTable(t =>
			{
				t.HasCheckConstraint(
					"CK_Categories_Name_Length",
					"length(\"Name\") <= 100");
			});
		}
	}
}

using HouseholdExpenses.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HouseholdExpenses.Data.Configurations
{
	public class ProductConfiguration : IEntityTypeConfiguration<Product>
	{
		public void Configure(EntityTypeBuilder<Product> builder)
		{
			builder.Property(p => p.Name)
				.IsRequired()
				.HasMaxLength(100);

			builder.Property<string>("NameKey")
				.IsRequired()
				.HasMaxLength(100);

			builder.HasIndex("NameKey")
				.IsUnique();

			builder.HasOne(p => p.Category)
				.WithMany()
				.HasForeignKey(p => p.CategoryId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.ToTable(t =>
			{
				t.HasCheckConstraint(
					"CK_Products_Name_Length",
					"length(\"Name\") <= 100");
			});
		}
	}
}

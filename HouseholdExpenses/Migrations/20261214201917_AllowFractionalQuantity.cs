using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseholdExpenses.Migrations;

/// <inheritdoc />
public partial class _20261214201917_AllowFractionalQuantity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Expenses_Quantity_Positive",
            table: "Expenses");

        migrationBuilder.AlterColumn<decimal>(
            name: "Quantity",
            table: "Expenses",
            type: "TEXT",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Expenses_Quantity_Positive",
            table: "Expenses",
            sql: "\"Quantity\" > 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Expenses_Quantity_Positive",
            table: "Expenses");

        migrationBuilder.AlterColumn<int>(
            name: "Quantity",
            table: "Expenses",
            type: "INTEGER",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "TEXT");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Expenses_Quantity_Positive",
            table: "Expenses",
            sql: "\"Quantity\" >= 1");
    }
}

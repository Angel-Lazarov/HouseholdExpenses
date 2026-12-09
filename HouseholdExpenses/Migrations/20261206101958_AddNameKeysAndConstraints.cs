using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseholdExpenses.Migrations;

/// <inheritdoc />
public partial class _20261206101958_AddNameKeysAndConstraints : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Expenses_Products_ProductId",
            table: "Expenses");

        migrationBuilder.DropForeignKey(
            name: "FK_Products_Categories_CategoryId",
            table: "Products");

        migrationBuilder.AddColumn<string>(
            name: "NameKey",
            table: "Products",
            type: "TEXT",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "NameKey",
            table: "Categories",
            type: "TEXT",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_Products_NameKey",
            table: "Products",
            column: "NameKey",
            unique: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Products_Name_Length",
            table: "Products",
            sql: "length(\"Name\") <= 100");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Expenses_Quantity_Positive",
            table: "Expenses",
            sql: "\"Quantity\" >= 1");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_NameKey",
            table: "Categories",
            column: "NameKey",
            unique: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Categories_Name_Length",
            table: "Categories",
            sql: "length(\"Name\") <= 100");

        migrationBuilder.AddForeignKey(
            name: "FK_Expenses_Products_ProductId",
            table: "Expenses",
            column: "ProductId",
            principalTable: "Products",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Products_Categories_CategoryId",
            table: "Products",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Expenses_Products_ProductId",
            table: "Expenses");

        migrationBuilder.DropForeignKey(
            name: "FK_Products_Categories_CategoryId",
            table: "Products");

        migrationBuilder.DropIndex(
            name: "IX_Products_NameKey",
            table: "Products");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Products_Name_Length",
            table: "Products");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Expenses_Quantity_Positive",
            table: "Expenses");

        migrationBuilder.DropIndex(
            name: "IX_Categories_NameKey",
            table: "Categories");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Categories_Name_Length",
            table: "Categories");

        migrationBuilder.DropColumn(
            name: "NameKey",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "NameKey",
            table: "Categories");

        migrationBuilder.AddForeignKey(
            name: "FK_Expenses_Products_ProductId",
            table: "Expenses",
            column: "ProductId",
            principalTable: "Products",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Products_Categories_CategoryId",
            table: "Products",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}

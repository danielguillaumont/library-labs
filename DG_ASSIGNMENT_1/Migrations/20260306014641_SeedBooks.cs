using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DG_ASSIGNMENT_1.Migrations
{
    /// <inheritdoc />
    public partial class SeedBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Author", "AvailableCopies", "Genre", "ISBN", "Title", "TotalCopies" },
                values: new object[,]
                {
                    { 1, "Gordon Ramsay", 3, "Cooking", "9781455525257", "Gordon Ramsay's Home Cooking", 3 },
                    { 2, "Robert Ludlum", 2, "Thriller", "9780553092741", "The Bourne Identity", 2 },
                    { 3, "Maurice Sendak", 4, "Children", "9780060254926", "Where the Wild Things Are", 4 },
                    { 4, "Douglas Adams", 2, "Sci-Fi", "9780345391803", "The Hitchhiker's Guide to the Galaxy", 2 },
                    { 5, "Gregg Hurwitz", 3, "Thriller", "9781250067845", "Orphan X", 3 },
                    { 6, "Joe Hyams", 3, "Martial Arts", "9780553275595", "Zen in the Martial Arts", 3 },
                    { 7, "Robert C. Martin", 4, "Technology", "9780132350884", "Clean Code", 4 },
                    { 8, "J.R.R. Tolkien", 4, "Fantasy", "9780547928227", "The Hobbit", 4 },
                    { 9, "Dan Brown", 3, "Mystery", "9780307474278", "The Da Vinci Code", 3 },
                    { 10, "Paulo Coelho", 2, "Fiction", "9780061122415", "The Alchemist", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 10);
        }
    }
}

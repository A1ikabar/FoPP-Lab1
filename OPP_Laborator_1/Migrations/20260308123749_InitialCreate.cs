using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace OPP_Laborator_1.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(nullable: false),
                    Country = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Readers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(nullable: false),
                    LibraryCardNumber = table.Column<string>(nullable: false),
                    PhoneNumber = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Readers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(nullable: false),
                    Genre = table.Column<int>(nullable: false),
                    PublicationYear = table.Column<int>(nullable: false),
                    AuthorId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Borrowings",
                columns: table => new
                {
                    ReaderId = table.Column<int>(nullable: false),
                    BookId = table.Column<int>(nullable: false),
                    BorrowedAt = table.Column<DateTime>(nullable: false),
                    ReturnedAt = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Borrowings", x => new { x.ReaderId, x.BookId });
                    table.ForeignKey(
                        name: "FK_Borrowings_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Borrowings_Readers_ReaderId",
                        column: x => x.ReaderId,
                        principalTable: "Readers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookId = table.Column<int>(nullable: false),
                    ReaderId = table.Column<int>(nullable: false),
                    Rating = table.Column<int>(nullable: false),
                    Comment = table.Column<string>(nullable: true),
                    ReviewDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Readers_ReaderId",
                        column: x => x.ReaderId,
                        principalTable: "Readers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Country", "FullName" },
                values: new object[] { 1, "United Kingdom", "George Orwell" });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Country", "FullName" },
                values: new object[] { 2, "USA", "Stephen King" });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Country", "FullName" },
                values: new object[] { 3, "United Kingdom", "J.K. Rowling" });

            migrationBuilder.InsertData(
                table: "Readers",
                columns: new[] { "Id", "FullName", "LibraryCardNumber", "PhoneNumber" },
                values: new object[] { 1, "Alexey Petrov", "LIB-001", "+7 (123) 456-78-90" });

            migrationBuilder.InsertData(
                table: "Readers",
                columns: new[] { "Id", "FullName", "LibraryCardNumber", "PhoneNumber" },
                values: new object[] { 2, "Maria Ivanova", "LIB-002", "+7 (234) 567-89-01" });

            migrationBuilder.InsertData(
                table: "Readers",
                columns: new[] { "Id", "FullName", "LibraryCardNumber", "PhoneNumber" },
                values: new object[] { 3, "Dmitry Volkov", "LIB-003", "+7 (345) 678-90-12" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "Genre", "PublicationYear", "Title" },
                values: new object[] { 1, 1, 1, 1949, "1984" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "Genre", "PublicationYear", "Title" },
                values: new object[] { 2, 1, 1, 1945, "Animal Farm" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "Genre", "PublicationYear", "Title" },
                values: new object[] { 3, 2, 9, 1977, "The Shining" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "Genre", "PublicationYear", "Title" },
                values: new object[] { 4, 3, 4, 1997, "Harry Potter and the Philosopher's Stone" });

            migrationBuilder.InsertData(
                table: "Borrowings",
                columns: new[] { "ReaderId", "BookId", "BorrowedAt", "ReturnedAt" },
                values: new object[] { 1, 1, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Borrowings",
                columns: new[] { "ReaderId", "BookId", "BorrowedAt", "ReturnedAt" },
                values: new object[] { 2, 3, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null });

            migrationBuilder.InsertData(
                table: "Borrowings",
                columns: new[] { "ReaderId", "BookId", "BorrowedAt", "ReturnedAt" },
                values: new object[] { 3, 4, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookId", "Comment", "Rating", "ReaderId", "ReviewDate" },
                values: new object[] { 1, 1, "Masterpiece!", 5, 1, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookId", "Comment", "Rating", "ReaderId", "ReviewDate" },
                values: new object[] { 2, 3, "Very scary and engaging", 4, 2, new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookId", "Comment", "Rating", "ReaderId", "ReviewDate" },
                values: new object[] { 3, 4, "Magical start to an amazing series", 5, 3, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BookId",
                table: "Borrowings",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookId",
                table: "Reviews",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ReaderId",
                table: "Reviews",
                column: "ReaderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Borrowings");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Readers");

            migrationBuilder.DropTable(
                name: "Authors");
        }
    }
}

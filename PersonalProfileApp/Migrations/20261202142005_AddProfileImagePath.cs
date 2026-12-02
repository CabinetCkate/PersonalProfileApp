using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalProfileApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Specialty = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ProfileImagePath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FirstName", "LastName", "ProfileImagePath", "Specialty" },
                values: new object[,]
                {
                    { 1, "Асыл", "Тлекулы", null, "Информатика" },
                    { 2, "Айжан", "Сағындық", null, "Бағдарламалық инженерия" },
                    { 3, "Дана", "Нұрлан", null, "Ақпараттық жүйелер" },
                    { 4, "Ерлан", "Бекен", null, "Компьютерлік ғылымдар" },
                    { 5, "Жанар", "Қали", null, "Киберқауіпсіздік" },
                    { 6, "Марат", "Омар", null, "Ақпараттық технологиялар" },
                    { 7, "Нұрсұлтан", "Әли", null, "Информатика" },
                    { 8, "Сәуле", "Әбдікәрім", null, "Бағдарламалық инженерия" },
                    { 9, "Темірлан", "Ибраев", null, "Ақпараттық жүйелер" },
                    { 10, "Лаура", "Жұмабаева", null, "Киберқауіпсіздік" },
                    { 11, "Қанат", "Ермек", null, "Компьютерлік ғылымдар" },
                    { 12, "Маржан", "Серік", null, "Ақпараттық технологиялар" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}

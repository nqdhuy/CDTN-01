using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KhoaCNTT.Migrations
{
    /// <inheritdoc />
    public partial class AddDiemThi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiemThis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MonThi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Diem = table.Column<double>(type: "float", nullable: false),
                    NgayThi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemThis", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiemThis");
        }
    }
}

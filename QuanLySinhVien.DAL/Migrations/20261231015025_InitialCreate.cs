using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLySinhVien.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Khoas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamThanhLap = table.Column<int>(type: "int", nullable: true),
                    TongSoGiangVien = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Khoas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SinhViens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiemTB = table.Column<double>(type: "float", nullable: true),
                    KhoaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SinhViens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SinhViens_Khoas_KhoaId",
                        column: x => x.KhoaId,
                        principalTable: "Khoas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Khoas",
                columns: new[] { "Id", "NamThanhLap", "TenKhoa", "TongSoGiangVien" },
                values: new object[,]
                {
                    { 1, 1995, "Công nghệ thông tin", 85 },
                    { 2, 1998, "Quản trị kinh doanh", 60 },
                    { 3, 2001, "Kỹ thuật Công trình", 45 },
                    { 4, 2005, "Ngôn ngữ Anh", 50 },
                    { 5, 2012, "Dược", 40 }
                });

            migrationBuilder.InsertData(
                table: "SinhViens",
                columns: new[] { "Id", "DiemTB", "GioiTinh", "HoTen", "KhoaId", "MaSV", "NgaySinh" },
                values: new object[,]
                {
                    { 1, 8.1999999999999993, "Nam", "Nguyễn Văn An", 1, "SV001", new DateTime(2003, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 7.5, "Nữ", "Trần Thị Bích", 2, "SV002", new DateTime(2003, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, "Nam", "Lê Văn Cường", 3, "SV003", new DateTime(2004, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SinhViens_KhoaId",
                table: "SinhViens",
                column: "KhoaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SinhViens");

            migrationBuilder.DropTable(
                name: "Khoas");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InstagramClone.Migrations
{
    /// <inheritdoc />
    public partial class ConvertPostToSingleMedia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostMedia");

            migrationBuilder.AddColumn<int>(
                name: "MediaType",
                table: "Posts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MediaUrl",
                table: "Posts",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MediaType", "MediaUrl" },
                values: new object[] { 0, "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=1080" });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MediaType", "MediaUrl" },
                values: new object[] { 0, "https://images.unsplash.com/photo-1519681393784-d120267933ba?w=1080" });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MediaType", "MediaUrl" },
                values: new object[] { 0, "https://images.unsplash.com/photo-1549887534-1541e9326642?w=1080" });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "MediaType", "MediaUrl" },
                values: new object[] { 0, "https://images.unsplash.com/photo-1514565131-fce0801e5785?w=1080" });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "MediaType", "MediaUrl" },
                values: new object[] { 0, "https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?w=1080" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MediaType",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "MediaUrl",
                table: "Posts");

            migrationBuilder.CreateTable(
                name: "PostMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostMedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostMedia_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PostMedia",
                columns: new[] { "Id", "CreatedAt", "Order", "PostId", "Type", "Url" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 10, 18, 30, 0, 0, DateTimeKind.Utc), 0, 1, 0, "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=1080" },
                    { 2, new DateTime(2024, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), 0, 2, 0, "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=1080" },
                    { 3, new DateTime(2024, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), 1, 2, 0, "https://images.unsplash.com/photo-1519681393784-d120267933ba?w=1080" },
                    { 4, new DateTime(2024, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), 2, 2, 0, "https://images.unsplash.com/photo-1454496522488-7a8e488e8606?w=1080" },
                    { 5, new DateTime(2024, 1, 12, 14, 0, 0, 0, DateTimeKind.Utc), 0, 3, 0, "https://images.unsplash.com/photo-1549887534-1541e9326642?w=1080" },
                    { 6, new DateTime(2024, 1, 12, 14, 0, 0, 0, DateTimeKind.Utc), 1, 3, 0, "https://images.unsplash.com/photo-1561214115-f2f134cc4912?w=1080" },
                    { 7, new DateTime(2024, 1, 13, 22, 0, 0, 0, DateTimeKind.Utc), 0, 4, 0, "https://images.unsplash.com/photo-1514565131-fce0801e5785?w=1080" },
                    { 8, new DateTime(2024, 1, 13, 22, 0, 0, 0, DateTimeKind.Utc), 1, 4, 0, "https://images.unsplash.com/photo-1476514525535-07fb3b4ae5f1?w=1080" },
                    { 9, new DateTime(2024, 1, 14, 9, 0, 0, 0, DateTimeKind.Utc), 0, 5, 0, "https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?w=1080" },
                    { 10, new DateTime(2024, 1, 14, 9, 0, 0, 0, DateTimeKind.Utc), 1, 5, 0, "https://images.unsplash.com/photo-1476514525535-07fb3b4ae5f1?w=1080" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PostMedia_PostId",
                table: "PostMedia",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_PostMedia_PostId_Order",
                table: "PostMedia",
                columns: new[] { "PostId", "Order" });
        }
    }
}

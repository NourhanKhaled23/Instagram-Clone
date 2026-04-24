using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstagramClone.Migrations
{
    /// <inheritdoc />
    public partial class AddStoryConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StoryViews_StoryId",
                table: "StoryViews");

            migrationBuilder.DropIndex(
                name: "IX_StoryReactions_StoryId",
                table: "StoryReactions");

            migrationBuilder.DropIndex(
                name: "IX_Stories_UserId",
                table: "Stories");

            migrationBuilder.CreateIndex(
                name: "IX_StoryViews_StoryId_ViewerId",
                table: "StoryViews",
                columns: new[] { "StoryId", "ViewerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StoryReactions_StoryId_UserId",
                table: "StoryReactions",
                columns: new[] { "StoryId", "UserId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_StoryReactions_Emoji",
                table: "StoryReactions",
                sql: "Emoji IN ('😂', '❤️', '🔥', '😮', '😢', '👏', '😍', '😡')");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_ExpiresAt",
                table: "Stories",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_UserId_ExpiresAt",
                table: "Stories",
                columns: new[] { "UserId", "ExpiresAt" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Stories_StoryType",
                table: "Stories",
                sql: "StoryType IN ('image', 'text')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StoryViews_StoryId_ViewerId",
                table: "StoryViews");

            migrationBuilder.DropIndex(
                name: "IX_StoryReactions_StoryId_UserId",
                table: "StoryReactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_StoryReactions_Emoji",
                table: "StoryReactions");

            migrationBuilder.DropIndex(
                name: "IX_Stories_ExpiresAt",
                table: "Stories");

            migrationBuilder.DropIndex(
                name: "IX_Stories_UserId_ExpiresAt",
                table: "Stories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Stories_StoryType",
                table: "Stories");

            migrationBuilder.CreateIndex(
                name: "IX_StoryViews_StoryId",
                table: "StoryViews",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StoryReactions_StoryId",
                table: "StoryReactions",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_UserId",
                table: "Stories",
                column: "UserId");
        }
    }
}

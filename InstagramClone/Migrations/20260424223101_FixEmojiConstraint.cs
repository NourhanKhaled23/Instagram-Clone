using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstagramClone.Migrations
{
    /// <inheritdoc />
    public partial class FixEmojiConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_StoryReactions_Emoji",
                table: "StoryReactions");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StoryReactions_Emoji",
                table: "StoryReactions",
                sql: "Emoji IN (N'😂', N'❤️', N'🔥', N'😮', N'😢', N'👏', N'😍', N'😡')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_StoryReactions_Emoji",
                table: "StoryReactions");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StoryReactions_Emoji",
                table: "StoryReactions",
                sql: "Emoji IN ('😂', '❤️', '🔥', '😮', '😢', '👏', '😍', '😡')");
        }
    }
}

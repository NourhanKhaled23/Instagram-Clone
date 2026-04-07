using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InstagramClone.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProfilePictureUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Follows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FollowerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FollowingId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Follows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Follows_AspNetUsers_FollowerId",
                        column: x => x.FollowerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Follows_AspNetUsers_FollowingId",
                        column: x => x.FollowingId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Posts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Caption = table.Column<string>(type: "nvarchar(2200)", maxLength: 2200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Posts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Likes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Likes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Likes_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Likes_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PostMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false)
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
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Bio", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfilePictureUrl", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "user-1", 0, "Photography enthusiast 📷", "STATIC-CONCURRENCY-STAMP-1", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "john@example.com", false, "John Doe", false, null, "JOHN@EXAMPLE.COM", "JOHN_DOE", null, null, false, "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150", "STATIC-SECURITY-STAMP-1", false, "john_doe" },
                    { "user-2", 0, "Travel & Adventure 🌍✈️", "STATIC-CONCURRENCY-STAMP-2", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "jane@example.com", false, "Jane Smith", false, null, "JANE@EXAMPLE.COM", "JANE_SMITH", null, null, false, "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=150", "STATIC-SECURITY-STAMP-2", false, "jane_smith" },
                    { "user-3", 0, "Digital Artist | Designer 🎨", "STATIC-CONCURRENCY-STAMP-3", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "alex@example.com", false, "Alex Creative", false, null, "ALEX@EXAMPLE.COM", "ALEX_CREATIVE", null, null, false, "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150", "STATIC-SECURITY-STAMP-3", false, "alex_creative" }
                });

            migrationBuilder.InsertData(
                table: "Follows",
                columns: new[] { "Id", "CreatedAt", "FollowerId", "FollowingId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 5, 10, 0, 0, 0, DateTimeKind.Utc), "user-1", "user-2" },
                    { 2, new DateTime(2024, 1, 5, 10, 0, 0, 0, DateTimeKind.Utc), "user-1", "user-3" },
                    { 3, new DateTime(2024, 1, 5, 11, 0, 0, 0, DateTimeKind.Utc), "user-2", "user-1" },
                    { 4, new DateTime(2024, 1, 5, 11, 0, 0, 0, DateTimeKind.Utc), "user-2", "user-3" },
                    { 5, new DateTime(2024, 1, 5, 12, 0, 0, 0, DateTimeKind.Utc), "user-3", "user-1" },
                    { 6, new DateTime(2024, 1, 5, 12, 0, 0, 0, DateTimeKind.Utc), "user-3", "user-2" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Caption", "CreatedAt", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, "Beautiful sunset at the beach 🌅 #nature #photography", new DateTime(2024, 1, 10, 18, 30, 0, 0, DateTimeKind.Utc), null, "user-1" },
                    { 2, "Exploring the mountains! 🏔️ #adventure #travel", new DateTime(2024, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "user-2" },
                    { 3, "New artwork finished! What do you think? 🎨 #art #design", new DateTime(2024, 1, 12, 14, 0, 0, 0, DateTimeKind.Utc), null, "user-3" },
                    { 4, "City lights at night ✨ #urban #nightphotography", new DateTime(2024, 1, 13, 22, 0, 0, 0, DateTimeKind.Utc), null, "user-1" },
                    { 5, "Road trip vibes 🚗 #travel #adventure", new DateTime(2024, 1, 14, 9, 0, 0, 0, DateTimeKind.Utc), null, "user-2" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "Content", "CreatedAt", "PostId", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, "Stunning photo! 😍", new DateTime(2024, 1, 10, 19, 0, 0, 0, DateTimeKind.Utc), 1, null, "user-2" },
                    { 2, "Where is this place?", new DateTime(2024, 1, 10, 20, 30, 0, 0, DateTimeKind.Utc), 1, null, "user-3" },
                    { 3, "Amazing views! 🏔️", new DateTime(2024, 1, 11, 12, 0, 0, 0, DateTimeKind.Utc), 2, null, "user-1" },
                    { 4, "Love your art style!", new DateTime(2024, 1, 12, 15, 0, 0, 0, DateTimeKind.Utc), 3, null, "user-1" },
                    { 5, "This is incredible! 🎨", new DateTime(2024, 1, 12, 16, 0, 0, 0, DateTimeKind.Utc), 3, null, "user-2" },
                    { 6, "Night photography at its best!", new DateTime(2024, 1, 13, 23, 0, 0, 0, DateTimeKind.Utc), 4, null, "user-3" },
                    { 7, "Take me with you next time! 🚗", new DateTime(2024, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), 5, null, "user-1" }
                });

            migrationBuilder.InsertData(
                table: "Likes",
                columns: new[] { "Id", "CreatedAt", "PostId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 10, 19, 0, 0, 0, DateTimeKind.Utc), 1, "user-2" },
                    { 2, new DateTime(2024, 1, 10, 20, 0, 0, 0, DateTimeKind.Utc), 1, "user-3" },
                    { 3, new DateTime(2024, 1, 11, 11, 0, 0, 0, DateTimeKind.Utc), 2, "user-1" },
                    { 4, new DateTime(2024, 1, 11, 12, 0, 0, 0, DateTimeKind.Utc), 2, "user-3" },
                    { 5, new DateTime(2024, 1, 12, 15, 0, 0, 0, DateTimeKind.Utc), 3, "user-1" },
                    { 6, new DateTime(2024, 1, 12, 16, 0, 0, 0, DateTimeKind.Utc), 3, "user-2" },
                    { 7, new DateTime(2024, 1, 13, 23, 0, 0, 0, DateTimeKind.Utc), 4, "user-2" },
                    { 8, new DateTime(2024, 1, 13, 23, 30, 0, 0, DateTimeKind.Utc), 4, "user-3" },
                    { 9, new DateTime(2024, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), 5, "user-1" },
                    { 10, new DateTime(2024, 1, 14, 11, 0, 0, 0, DateTimeKind.Utc), 5, "user-3" }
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
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_PostId",
                table: "Comments",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowerId",
                table: "Follows",
                column: "FollowerId");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowerId_FollowingId",
                table: "Follows",
                columns: new[] { "FollowerId", "FollowingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowingId",
                table: "Follows",
                column: "FollowingId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_PostId",
                table: "Likes",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_UserId_PostId",
                table: "Likes",
                columns: new[] { "UserId", "PostId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostMedia_PostId",
                table: "PostMedia",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_PostMedia_PostId_Order",
                table: "PostMedia",
                columns: new[] { "PostId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_Posts_CreatedAt",
                table: "Posts",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_UserId",
                table: "Posts",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Follows");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "PostMedia");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Posts");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}

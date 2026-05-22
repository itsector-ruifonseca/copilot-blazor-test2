using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StickerVault.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddStickerDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stickers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    PictureUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Rarity = table.Column<int>(type: "INTEGER", nullable: false),
                    SeriesName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stickers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TradeProposals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OffererId = table.Column<string>(type: "TEXT", nullable: false),
                    ReceiverId = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Message = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeProposals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeProposals_AspNetUsers_OffererId",
                        column: x => x.OffererId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TradeProposals_AspNetUsers_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserStickerEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    StickerId = table.Column<int>(type: "INTEGER", nullable: false),
                    OwnedCount = table.Column<int>(type: "INTEGER", nullable: false),
                    ForTradeCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserStickerEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserStickerEntries_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserStickerEntries_Stickers_StickerId",
                        column: x => x.StickerId,
                        principalTable: "Stickers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TradeProposalItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TradeProposalId = table.Column<int>(type: "INTEGER", nullable: false),
                    StickerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    Direction = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeProposalItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeProposalItems_Stickers_StickerId",
                        column: x => x.StickerId,
                        principalTable: "Stickers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TradeProposalItems_TradeProposals_TradeProposalId",
                        column: x => x.TradeProposalId,
                        principalTable: "TradeProposals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Stickers",
                columns: new[] { "Id", "Name", "Number", "PictureUrl", "Rarity", "SeriesName" },
                values: new object[,]
                {
                    { 1, "Sticker #1", 1, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 2, "Sticker #2", 2, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 3, "Sticker #3", 3, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 4, "Sticker #4", 4, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 5, "Sticker #5", 5, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 6, "Sticker #6", 6, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 7, "Sticker #7", 7, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 8, "Sticker #8", 8, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 9, "Sticker #9", 9, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 10, "Sticker #10", 10, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 11, "Sticker #11", 11, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 12, "Sticker #12", 12, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 13, "Sticker #13", 13, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 14, "Sticker #14", 14, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 15, "Sticker #15", 15, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 16, "Sticker #16", 16, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 17, "Sticker #17", 17, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 18, "Sticker #18", 18, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 19, "Sticker #19", 19, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 20, "Sticker #20", 20, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 21, "Sticker #21", 21, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 22, "Sticker #22", 22, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 23, "Sticker #23", 23, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 24, "Sticker #24", 24, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 25, "Sticker #25", 25, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 26, "Sticker #26", 26, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 27, "Sticker #27", 27, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 28, "Sticker #28", 28, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 29, "Sticker #29", 29, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 30, "Sticker #30", 30, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 31, "Sticker #31", 31, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 32, "Sticker #32", 32, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 33, "Sticker #33", 33, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 34, "Sticker #34", 34, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 35, "Sticker #35", 35, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 36, "Sticker #36", 36, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 37, "Sticker #37", 37, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 38, "Sticker #38", 38, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 39, "Sticker #39", 39, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 40, "Sticker #40", 40, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 41, "Sticker #41", 41, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 42, "Sticker #42", 42, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 43, "Sticker #43", 43, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 44, "Sticker #44", 44, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 45, "Sticker #45", 45, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 46, "Sticker #46", 46, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 47, "Sticker #47", 47, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 48, "Sticker #48", 48, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 49, "Sticker #49", 49, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 50, "Sticker #50", 50, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 51, "Sticker #51", 51, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 52, "Sticker #52", 52, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 53, "Sticker #53", 53, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 54, "Sticker #54", 54, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 55, "Sticker #55", 55, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 56, "Sticker #56", 56, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 57, "Sticker #57", 57, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 58, "Sticker #58", 58, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 59, "Sticker #59", 59, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 60, "Sticker #60", 60, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 61, "Sticker #61", 61, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 62, "Sticker #62", 62, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 63, "Sticker #63", 63, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 64, "Sticker #64", 64, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 65, "Sticker #65", 65, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 66, "Sticker #66", 66, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 67, "Sticker #67", 67, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 68, "Sticker #68", 68, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 69, "Sticker #69", 69, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 70, "Sticker #70", 70, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 71, "Sticker #71", 71, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 72, "Sticker #72", 72, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 73, "Sticker #73", 73, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 74, "Sticker #74", 74, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 75, "Sticker #75", 75, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 76, "Sticker #76", 76, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 77, "Sticker #77", 77, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 78, "Sticker #78", 78, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 79, "Sticker #79", 79, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 80, "Sticker #80", 80, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 81, "Sticker #81", 81, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 82, "Sticker #82", 82, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 83, "Sticker #83", 83, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 84, "Sticker #84", 84, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 85, "Sticker #85", 85, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 86, "Sticker #86", 86, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 87, "Sticker #87", 87, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 88, "Sticker #88", 88, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 89, "Sticker #89", 89, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 90, "Sticker #90", 90, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 91, "Sticker #91", 91, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 92, "Sticker #92", 92, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 93, "Sticker #93", 93, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 94, "Sticker #94", 94, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 95, "Sticker #95", 95, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 96, "Sticker #96", 96, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 97, "Sticker #97", 97, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 98, "Sticker #98", 98, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 99, "Sticker #99", 99, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 100, "Sticker #100", 100, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 101, "Sticker #101", 101, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 102, "Sticker #102", 102, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 103, "Sticker #103", 103, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 104, "Sticker #104", 104, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 105, "Sticker #105", 105, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 106, "Sticker #106", 106, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 107, "Sticker #107", 107, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 108, "Sticker #108", 108, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 109, "Sticker #109", 109, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 110, "Sticker #110", 110, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 111, "Sticker #111", 111, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 112, "Sticker #112", 112, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 113, "Sticker #113", 113, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 114, "Sticker #114", 114, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 115, "Sticker #115", 115, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 116, "Sticker #116", 116, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 117, "Sticker #117", 117, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 118, "Sticker #118", 118, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 119, "Sticker #119", 119, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 120, "Sticker #120", 120, "/images/stickers/placeholder.png", 0, "World Cup 2026" },
                    { 121, "Sticker #121", 121, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 122, "Sticker #122", 122, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 123, "Sticker #123", 123, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 124, "Sticker #124", 124, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 125, "Sticker #125", 125, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 126, "Sticker #126", 126, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 127, "Sticker #127", 127, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 128, "Sticker #128", 128, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 129, "Sticker #129", 129, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 130, "Sticker #130", 130, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 131, "Sticker #131", 131, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 132, "Sticker #132", 132, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 133, "Sticker #133", 133, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 134, "Sticker #134", 134, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 135, "Sticker #135", 135, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 136, "Sticker #136", 136, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 137, "Sticker #137", 137, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 138, "Sticker #138", 138, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 139, "Sticker #139", 139, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 140, "Sticker #140", 140, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 141, "Sticker #141", 141, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 142, "Sticker #142", 142, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 143, "Sticker #143", 143, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 144, "Sticker #144", 144, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 145, "Sticker #145", 145, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 146, "Sticker #146", 146, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 147, "Sticker #147", 147, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 148, "Sticker #148", 148, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 149, "Sticker #149", 149, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 150, "Sticker #150", 150, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 151, "Sticker #151", 151, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 152, "Sticker #152", 152, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 153, "Sticker #153", 153, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 154, "Sticker #154", 154, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 155, "Sticker #155", 155, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 156, "Sticker #156", 156, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 157, "Sticker #157", 157, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 158, "Sticker #158", 158, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 159, "Sticker #159", 159, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 160, "Sticker #160", 160, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 161, "Sticker #161", 161, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 162, "Sticker #162", 162, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 163, "Sticker #163", 163, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 164, "Sticker #164", 164, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 165, "Sticker #165", 165, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 166, "Sticker #166", 166, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 167, "Sticker #167", 167, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 168, "Sticker #168", 168, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 169, "Sticker #169", 169, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 170, "Sticker #170", 170, "/images/stickers/placeholder.png", 1, "World Cup 2026" },
                    { 171, "Sticker #171", 171, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 172, "Sticker #172", 172, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 173, "Sticker #173", 173, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 174, "Sticker #174", 174, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 175, "Sticker #175", 175, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 176, "Sticker #176", 176, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 177, "Sticker #177", 177, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 178, "Sticker #178", 178, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 179, "Sticker #179", 179, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 180, "Sticker #180", 180, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 181, "Sticker #181", 181, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 182, "Sticker #182", 182, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 183, "Sticker #183", 183, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 184, "Sticker #184", 184, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 185, "Sticker #185", 185, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 186, "Sticker #186", 186, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 187, "Sticker #187", 187, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 188, "Sticker #188", 188, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 189, "Sticker #189", 189, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 190, "Sticker #190", 190, "/images/stickers/placeholder.png", 2, "World Cup 2026" },
                    { 191, "Sticker #191", 191, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 192, "Sticker #192", 192, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 193, "Sticker #193", 193, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 194, "Sticker #194", 194, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 195, "Sticker #195", 195, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 196, "Sticker #196", 196, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 197, "Sticker #197", 197, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 198, "Sticker #198", 198, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 199, "Sticker #199", 199, "/images/stickers/placeholder.png", 3, "World Cup 2026" },
                    { 200, "Sticker #200", 200, "/images/stickers/placeholder.png", 3, "World Cup 2026" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TradeProposalItems_StickerId",
                table: "TradeProposalItems",
                column: "StickerId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeProposalItems_TradeProposalId",
                table: "TradeProposalItems",
                column: "TradeProposalId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeProposals_OffererId",
                table: "TradeProposals",
                column: "OffererId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeProposals_ReceiverId",
                table: "TradeProposals",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_UserStickerEntries_StickerId",
                table: "UserStickerEntries",
                column: "StickerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserStickerEntries_UserId_StickerId",
                table: "UserStickerEntries",
                columns: new[] { "UserId", "StickerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TradeProposalItems");

            migrationBuilder.DropTable(
                name: "UserStickerEntries");

            migrationBuilder.DropTable(
                name: "TradeProposals");

            migrationBuilder.DropTable(
                name: "Stickers");
        }
    }
}
